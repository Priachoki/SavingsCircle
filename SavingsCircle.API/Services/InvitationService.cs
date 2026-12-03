using SavingsCircle.API.DTOs.Invitations;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Repositories.Interfaces;
using System.Buffers.Text;
using System.Security.Cryptography;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services;

// Invitations: the treasurer makes either a shared link (anyone with it can join)
// or a personal invite (only the invited person can join, once).
// Idea suggested by my lecturer instead of only adding members by email.
public class InvitationService : IInvitationService
{
    private readonly IInvitationRepository _invitations;
    private readonly ISavingsGroupRepository _groups;
    private readonly IMembershipRepository _memberships;
    private readonly IUserRepository _users;
    private readonly IGroupAccessService _access;

    public InvitationService(
        IInvitationRepository invitations,
        ISavingsGroupRepository groups,
        IMembershipRepository memberships,
        IUserRepository users,
        IGroupAccessService access)
    {
        _invitations = invitations;
        _groups = groups;
        _memberships = memberships;
        _users = users;
        _access = access;
    }

    // UC15 - only the treasurer, and only before the group starts
    public async Task<InvitationDto> CreateAsync(int groupId, int userId, CreateInvitationRequest request)
    {
        var group = await _access.GetGroupForTreasurerAsync(groupId, userId);
        GroupRules.EnsureOpen(group, "create invitations for");

        string? email = null;
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            // Same format as emails saved at register, so they match later
            email = request.Email.Trim().ToLowerInvariant();

            // No point inviting someone who is already in the group
            var invitedUser = await _users.GetByEmailAsync(email);
            if (invitedUser != null && group.Memberships.Any(m => m.UserId == invitedUser.Id))
                throw new ConflictException("That person is already a member of this group.");
        }

        var invitation = new Invitation
        {
            GroupId = groupId,
            CreatedByUserId = userId,
            Token = NewToken(),
            InvitedEmail = email,
            ExpiresAt = DateTime.UtcNow.AddDays(request.ExpiresInDays),
            // Personal invites can only be used once
            MaxUses = email != null ? 1 : request.MaxUses,
            TimesUsed = 0,
            IsRevoked = false
        };

        await _invitations.AddAsync(invitation);
        await _invitations.SaveChangesAsync();

        return ToDto(invitation);
    }

    // UC16 - the treasurer sees all invites for their group
    public async Task<List<InvitationDto>> GetForGroupAsync(int groupId, int userId)
    {
        await _access.GetGroupForTreasurerAsync(groupId, userId);

        var invitations = await _invitations.GetByGroupAsync(groupId);
        return invitations.Select(ToDto).ToList();
    }

    // UC17 - the treasurer switches an invite off
    public async Task RevokeAsync(int invitationId, int userId)
    {
        var invitation = await _invitations.GetByIdAsync(invitationId)
            ?? throw new NotFoundException("Invitation not found.");

        await _access.GetGroupForTreasurerAsync(invitation.GroupId, userId);

        // Revoking twice changes nothing (idempotent)
        if (invitation.IsRevoked) return;

        invitation.IsRevoked = true;
        _invitations.Update(invitation);
        await _invitations.SaveChangesAsync();
    }

    // UC18 - what someone sees when they open the link (no login needed)
    public async Task<InvitationPreviewDto> PreviewAsync(string token)
    {
        var invitation = await _invitations.GetByTokenAsync(token)
            ?? throw new NotFoundException("Invitation link not found.");

        var group = await _groups.GetByIdAsync(invitation.GroupId)
            ?? throw new NotFoundException("Group not found.");

        // Don't show who a personal invite is for - just that it is personal (privacy)
        return new InvitationPreviewDto(
            group.Name,
            group.ContributionAmount,
            group.Currency,
            group.Frequency,
            group.StartDate,
            IsPersonal: invitation.InvitedEmail != null,
            IsValid: IsValid(invitation));
    }

    // UC19 - join a group with an invite
    public async Task<JoinResultDto> AcceptAsync(string token, int userId)
    {
        var invitation = await _invitations.GetByTokenAsync(token)
            ?? throw new NotFoundException("Invitation link not found.");

        // 410 Gone - the invite was real but can't be used any more
        if (invitation.IsRevoked)
            throw new GoneException("This invitation has been cancelled.");
        if (invitation.ExpiresAt < DateTime.UtcNow)
            throw new GoneException("This invitation has expired.");
        if (invitation.MaxUses.HasValue && invitation.TimesUsed >= invitation.MaxUses.Value)
            throw new GoneException("This invitation has already been used.");

        // Personal invite - only the invited person can use it
        if (invitation.InvitedEmail != null)
        {
            var user = await _users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            if (user.Email != invitation.InvitedEmail)
                throw new ForbiddenException("This invitation was sent to someone else.");
        }

        var group = await _groups.GetWithMembersAsync(invitation.GroupId)
            ?? throw new NotFoundException("Group not found.");

        if (group.Memberships.Any(m => m.UserId == userId))
            throw new ConflictException("You are already a member of this group.");

        // Same rule as adding by email - nobody joins after the group has started
        GroupRules.EnsureOpen(group, "join");

        var membership = new Membership
        {
            UserId = userId,
            GroupId = group.Id,
            Role = MemberRole.Member,
            JoinedAt = DateTime.UtcNow
        };

        await _memberships.AddAsync(membership);
        invitation.TimesUsed++;

        // One save stores the new member and the use count together (DbContext = unit of work)
        await _memberships.SaveChangesAsync();

        return new JoinResultDto(group.Id, group.Name, membership.Id, membership.Role);
    }

    // UC20 - personal invites waiting for me ("inbox" inside the app, no real email sent)
    public async Task<List<MyInvitationDto>> GetMyInvitationsAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        var invitations = await _invitations.GetForEmailAsync(user.Email);

        return invitations
            .Where(IsValid)
            .Select(i => new MyInvitationDto(
                i.Token,
                i.GroupId,
                i.Group.Name,
                i.Group.ContributionAmount,
                i.Group.Currency,
                i.Group.Frequency,
                i.ExpiresAt))
            .ToList();
    }

    // Random, hard-to-guess token that is safe to put in a URL
    // Source: Microsoft Learn - RandomNumberGenerator and Base64Url
    private static string NewToken() =>
        Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(12));

    private static bool IsValid(Invitation i) =>
        !i.IsRevoked
        && i.ExpiresAt > DateTime.UtcNow
        && (!i.MaxUses.HasValue || i.TimesUsed < i.MaxUses.Value);

    private static InvitationDto ToDto(Invitation i) => new(
        i.Id,
        i.GroupId,
        i.Token,
        i.InvitedEmail,
        i.ExpiresAt,
        i.MaxUses,
        i.TimesUsed,
        i.IsRevoked,
        IsValid(i));
}