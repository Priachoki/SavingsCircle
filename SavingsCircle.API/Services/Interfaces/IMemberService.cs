using SavingsCircle.API.Dtos.Groups;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface IMemberService
    {
        Task<MemberDto> AddMemberAsync(int groupId, AddMemberRequest request, int userId);
        Task RemoveMemberAsync(int groupId, int membershipId, int userId);
        Task<GroupDetailDto> SetPayoutOrderAsync(int groupId, PayoutOrderRequest request, int userId);
        Task<GroupDetailDto> StartGroupAsync(int groupId, int userId);
    }
}
