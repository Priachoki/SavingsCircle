using SavingsCircle.API.DTOs.Invitations;

namespace SavingsCircle.API.Services.Interfaces;

// What the invitations service can do - the controller depends on this, not the class
public interface IInvitationService
{
    Task<InvitationDto> CreateAsync(int groupId, int userId, CreateInvitationRequest request);
    Task<List<InvitationDto>> GetForGroupAsync(int groupId, int userId);
    Task RevokeAsync(int invitationId, int userId);
    Task<InvitationPreviewDto> PreviewAsync(string token);
    Task<JoinResultDto> AcceptAsync(string token, int userId);
    Task<List<MyInvitationDto>> GetMyInvitationsAsync(int userId);
}