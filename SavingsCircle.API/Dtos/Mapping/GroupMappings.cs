using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Mapping
{
    
    public static class GroupMappings
    {
        public static GroupSummaryDto ToSummaryDto(this SavingsGroup group, int currentUserId)
        {
            Membership? mine = group.Memberships.FirstOrDefault(m => m.UserId == currentUserId);

            return new GroupSummaryDto(group.Id, group.Name, group.ContributionAmount, group.Currency,
                group.Frequency, group.Status, group.Memberships.Count, mine?.Role);
        }

        public static GroupDetailDto ToDetailDto(this SavingsGroup group)
        {
           
            List<MemberDto> members = group.Memberships
                .OrderBy(m => m.PayoutPosition ?? int.MaxValue)
                .ThenBy(m => m.JoinedAt)
                .Select(m => m.ToMemberDto())
                .ToList();

            return new GroupDetailDto(group.Id, group.Name, group.ContributionAmount, group.Currency,
                group.Frequency, group.StartDate, group.Status, group.CreatedAt, members);
        }

        public static MemberDto ToMemberDto(this Membership membership)
        {
            return new MemberDto(membership.Id, membership.UserId, membership.User.FullName,
                membership.User.Email, membership.Role, membership.PayoutPosition);
        }
    }
}