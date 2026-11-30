using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Mapping;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services
{
    // the rules for who is in a group, the payout order, and starting the group
    public class MemberService : IMemberService
    {
        private readonly IGroupAccessService _access;
        private readonly IUserRepository _users;
        private readonly IMembershipRepository _memberships;
        private readonly IRoundRepository _rounds;

        public MemberService(IGroupAccessService access, IUserRepository users,
            IMembershipRepository memberships, IRoundRepository rounds)
        {
            _access = access;
            _users = users;
            _memberships = memberships;
            _rounds = rounds;
        }

        // UC6: the treasurer adds a registered user by email
        public async Task<MemberDto> AddMemberAsync(int groupId, AddMemberRequest request, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            GroupRules.EnsureOpen(group, "add members");

            string email = request.Email.Trim().ToLowerInvariant();
            User newMember = await _users.GetByEmailAsync(email)
                ?? throw new NotFoundException("There is no account with that email. They need to register first.");

            // AC6.1
            if (group.Memberships.Any(m => m.UserId == newMember.Id))
            {
                throw new ConflictException($"{newMember.FullName} is already in this group.");
            }

            var membership = new Membership { GroupId = group.Id, User = newMember, Role = MemberRole.Member };

            await _memberships.AddAsync(membership);
            await _memberships.SaveChangesAsync();

            return membership.ToMemberDto();
        }

        // UC6: the treasurer removes a member (not themselves) before the group starts
        public async Task RemoveMemberAsync(int groupId, int membershipId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            GroupRules.EnsureOpen(group, "remove members");

            Membership membership = group.Memberships.FirstOrDefault(m => m.Id == membershipId)
                ?? throw new NotFoundException($"Member {membershipId} was not found in this group.");

            // otherwise nobody would be left to manage the group
            if (membership.Role == MemberRole.Treasurer)
            {
                throw new BadRequestException("The treasurer can't be removed from the group.");
            }

            _memberships.Remove(membership);
            await _memberships.SaveChangesAsync();
        }

        // UC8: the treasurer decides who gets the pot first, second, third...
        public async Task<GroupDetailDto> SetPayoutOrderAsync(int groupId, PayoutOrderRequest request, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            GroupRules.EnsureOpen(group, "change the payout order");

            // the list must contain every member of the group exactly once
            var groupIds = group.Memberships.Select(m => m.Id).OrderBy(id => id);
            var requestIds = request.MembershipIds.OrderBy(id => id);

            if (!groupIds.SequenceEqual(requestIds))
            {
                throw new BadRequestException("The payout order must list every member of the group exactly once.");
            }

            // first in the list gets position 1, and so on
            for (int i = 0; i < request.MembershipIds.Count; i++)
            {
                Membership member = group.Memberships.First(m => m.Id == request.MembershipIds[i]);
                member.PayoutPosition = i + 1;
            }

            await _memberships.SaveChangesAsync();
            return group.ToDetailDto();
        }

        // UC9: starting the group makes it Active and creates round 1
        public async Task<GroupDetailDto> StartGroupAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            GroupRules.EnsureOpen(group, "start it again");

            // AC9.1
            if (group.Memberships.Count < 2)
            {
                throw new BadRequestException("A group needs at least 2 members to start.");
            }

            // if the treasurer never set an order, use the order people joined in
            if (group.Memberships.Any(m => m.PayoutPosition == null))
            {
                int position = 1;
                foreach (Membership member in group.Memberships.OrderBy(m => m.JoinedAt).ThenBy(m => m.Id))
                {
                    member.PayoutPosition = position++;
                }
            }

            Membership firstRecipient = group.Memberships.First(m => m.PayoutPosition == 1);

            group.Status = GroupStatus.Active;

            await _rounds.AddAsync(new Round
            {
                GroupId = group.Id,
                RoundNumber = 1,
                RecipientMembership = firstRecipient,
                DueDate = group.StartDate,
                State = RoundState.Collecting
            });

            // the status, positions and round 1 all save together (one DbContext = one unit of work)
            await _rounds.SaveChangesAsync();

            return group.ToDetailDto();
        }
    }
}