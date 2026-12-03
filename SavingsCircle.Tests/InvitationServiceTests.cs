using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.DTOs.Invitations;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Services;

namespace SavingsCircle.Tests;

// Tests for the invitation rules (shared links and personal invites).
// Each test gets its own fresh in-memory database.
public class InvitationServiceTests
{
    private readonly SavingsCircleDbContext _db;
    private readonly InvitationService _service;
    private readonly User _treasurer;
    private readonly User _member;
    private readonly User _outsider;
    private readonly SavingsGroup _group;

    public InvitationServiceTests()
    {
        var options = new DbContextOptionsBuilder<SavingsCircleDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new SavingsCircleDbContext(options);

        // Three people: the treasurer, a normal member, and someone not in the group yet
        _treasurer = NewUser("Amina Test", "amina@test.com");
        _member = NewUser("Sean Test", "sean@test.com");
        _outsider = NewUser("Wanjiru Test", "wanjiru@test.com");
        _db.Set<User>().AddRange(_treasurer, _member, _outsider);

        // An open group that hasn't started yet
        _group = new SavingsGroup
        {
            Name = "Test Group",
            ContributionAmount = 50,
            Currency = "EUR",
            Frequency = GroupFrequency.Monthly,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            Status = GroupStatus.Open
        };
        _db.Set<SavingsGroup>().Add(_group);

        _db.Set<Membership>().AddRange(
            new Membership { User = _treasurer, Group = _group, Role = MemberRole.Treasurer, JoinedAt = DateTime.UtcNow },
            new Membership { User = _member, Group = _group, Role = MemberRole.Member, JoinedAt = DateTime.UtcNow });

        _db.SaveChanges();

        // Real repositories and access checks, same as the API uses
        var groups = new SavingsGroupRepository(_db);
        _service = new InvitationService(
            new InvitationRepository(_db),
            groups,
            new MembershipRepository(_db),
            new UserRepository(_db),
            new GroupAccessService(groups));
    }

    [Fact]
    public async Task Accept_SharedLink_AddsMemberAndCountsTheUse()
    {
        // Arrange
        var invite = await AddInvite();

        // Act
        var result = await _service.AcceptAsync(invite.Token, _outsider.Id);

        // Assert
        Assert.Equal(_group.Id, result.GroupId);
        Assert.Equal(MemberRole.Member, result.Role);
        Assert.True(await _db.Set<Membership>()
            .AnyAsync(m => m.GroupId == _group.Id && m.UserId == _outsider.Id));
        Assert.Equal(1, invite.TimesUsed);
    }

    [Theory]
    [InlineData("revoked")]
    [InlineData("expired")]
    [InlineData("used up")]
    public async Task Accept_LinkThatCannotBeUsed_ThrowsGone(string reason)
    {
        // Arrange - a link that existed but is finished
        var invite = await AddInvite(i =>
        {
            if (reason == "revoked") i.IsRevoked = true;
            if (reason == "expired") i.ExpiresAt = DateTime.UtcNow.AddDays(-1);
            if (reason == "used up") { i.MaxUses = 1; i.TimesUsed = 1; }
        });

        // Act + Assert - 410 Gone
        await Assert.ThrowsAsync<GoneException>(
            () => _service.AcceptAsync(invite.Token, _outsider.Id));
    }

    [Fact]
    public async Task Accept_PersonalInviteByWrongPerson_ThrowsForbidden()
    {
        // Arrange - personal invite for someone else
        var invite = await AddInvite(i =>
        {
            i.InvitedEmail = "someone.else@test.com";
            i.MaxUses = 1;
        });

        // Act + Assert - 403
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.AcceptAsync(invite.Token, _outsider.Id));
    }

    [Fact]
    public async Task Accept_PersonalInviteByInvitedPerson_Works()
    {
        // Arrange - personal invite for the outsider's own email
        var invite = await AddInvite(i =>
        {
            i.InvitedEmail = _outsider.Email;
            i.MaxUses = 1;
        });

        // Act
        var result = await _service.AcceptAsync(invite.Token, _outsider.Id);

        // Assert
        Assert.Equal(_group.Id, result.GroupId);
    }

    [Fact]
    public async Task Accept_AlreadyMember_ThrowsConflict()
    {
        // Arrange
        var invite = await AddInvite();

        // Act + Assert - Sean is already in the group, so 409
        await Assert.ThrowsAsync<ConflictException>(
            () => _service.AcceptAsync(invite.Token, _member.Id));
    }

    [Fact]
    public async Task Create_ByNormalMember_ThrowsForbidden()
    {
        // Act + Assert - only the treasurer can make invites
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.CreateAsync(_group.Id, _member.Id, new CreateInvitationRequest()));
    }

    [Fact]
    public async Task Create_PersonalInvite_IsSingleUseWithTidiedEmail()
    {
        // Arrange - messy email typed by the treasurer
        var request = new CreateInvitationRequest { Email = "  New.Person@Test.com ", MaxUses = 10 };

        // Act
        var result = await _service.CreateAsync(_group.Id, _treasurer.Id, request);

        // Assert - lower case, trimmed, and always single use
        Assert.Equal("new.person@test.com", result.InvitedEmail);
        Assert.Equal(1, result.MaxUses);
        Assert.True(result.IsValid);
    }

    // Helpers

    private static User NewUser(string name, string email) => new()
    {
        FullName = name,
        Email = email,
        PasswordHash = "not-used-in-these-tests",
        CreatedAt = DateTime.UtcNow
    };

    // Adds an invitation for the test group; "change" lets a test tweak it first
    private async Task<Invitation> AddInvite(Action<Invitation>? change = null)
    {
        var invite = new Invitation
        {
            GroupId = _group.Id,
            CreatedByUserId = _treasurer.Id,
            Token = Guid.NewGuid().ToString("N")[..16],
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            TimesUsed = 0,
            IsRevoked = false
        };
        change?.Invoke(invite);

        _db.Set<Invitation>().Add(invite);
        await _db.SaveChangesAsync();
        return invite;
    }
}