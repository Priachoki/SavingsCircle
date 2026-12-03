using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.DTOs.Invitations;
using SavingsCircle.API.Extensions;
using SavingsCircle.API.Services;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationService _invitations;

    public InvitationsController(IInvitationService invitations)
    {
        _invitations = invitations;
    }

    // UC15 - treasurer creates a shared link or a personal invite
    [HttpPost("groups/{groupId:int}/invitations")]
    public async Task<ActionResult<InvitationDto>> Create(int groupId, CreateInvitationRequest request)
    {
        var invitation = await _invitations.CreateAsync(groupId, User.GetUserId(), request);
        return Created($"/api/invitations/{invitation.Token}", invitation);
    }

    // UC16 - treasurer sees the group's invites
    [HttpGet("groups/{groupId:int}/invitations")]
    public async Task<ActionResult<List<InvitationDto>>> GetForGroup(int groupId)
    {
        return Ok(await _invitations.GetForGroupAsync(groupId, User.GetUserId()));
    }

    // UC17 - treasurer cancels an invite
    [HttpDelete("invitations/{id:int}")]
    public async Task<IActionResult> Revoke(int id)
    {
        await _invitations.RevokeAsync(id, User.GetUserId());
        return NoContent();
    }

    // UC18 - anyone who opens the link sees which group it is for
    [AllowAnonymous]
    [HttpGet("invitations/{token}")]
    public async Task<ActionResult<InvitationPreviewDto>> Preview(string token)
    {
        return Ok(await _invitations.PreviewAsync(token));
    }

    // UC19 - logged-in user joins with the invite
    [HttpPost("invitations/{token}/accept")]
    public async Task<ActionResult<JoinResultDto>> Accept(string token)
    {
        return Ok(await _invitations.AcceptAsync(token, User.GetUserId()));
    }

    // UC20 - my personal invites
    [HttpGet("me/invitations")]
    public async Task<ActionResult<List<MyInvitationDto>>> MyInvitations()
    {
        return Ok(await _invitations.GetMyInvitationsAsync(User.GetUserId()));
    }
}