using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Extensions;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Controllers
{
    // members, payout order and starting a group (all nested under one group)
    [ApiController]
    [Authorize]
    [Route("api/groups/{groupId:int}")]
    public class GroupMembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public GroupMembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // POST api/groups/5/members (UC6)
        [HttpPost("members")]
        public async Task<ActionResult<MemberDto>> AddMember(int groupId, AddMemberRequest request)
        {
            MemberDto member = await _memberService.AddMemberAsync(groupId, request, User.GetUserId());
            return CreatedAtAction(nameof(GroupsController.GetGroup), "Groups", new { id = groupId }, member);
        }

        // DELETE api/groups/5/members/12 (UC6)
        [HttpDelete("members/{membershipId:int}")]
        public async Task<IActionResult> RemoveMember(int groupId, int membershipId)
        {
            await _memberService.RemoveMemberAsync(groupId, membershipId, User.GetUserId());
            return NoContent();
        }

        // PUT api/groups/5/payout-order (UC8)
        [HttpPut("payout-order")]
        public async Task<ActionResult<GroupDetailDto>> SetPayoutOrder(int groupId, PayoutOrderRequest request)
        {
            return Ok(await _memberService.SetPayoutOrderAsync(groupId, request, User.GetUserId()));
        }

        // POST api/groups/5/start (UC9)
        [HttpPost("start")]
        public async Task<ActionResult<GroupDetailDto>> StartGroup(int groupId)
        {
            return Ok(await _memberService.StartGroupAsync(groupId, User.GetUserId()));
        }
    }
}