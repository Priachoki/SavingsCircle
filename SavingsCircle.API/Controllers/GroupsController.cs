using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Extensions;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Controllers
{
    [ApiController]
    [Authorize] // every endpoint here needs a valid token
    [Route("api/groups")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        // GET api/groups (UC4)
        [HttpGet]
        public async Task<ActionResult<List<GroupSummaryDto>>> GetMyGroups()
        {
            return Ok(await _groupService.GetMyGroupsAsync(User.GetUserId()));
        }

        // GET api/groups/5 (UC4)
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GroupDetailDto>> GetGroup(int id)
        {
            return Ok(await _groupService.GetGroupAsync(id, User.GetUserId()));
        }

        // POST api/groups (UC3)
        [HttpPost]
        public async Task<ActionResult<GroupDetailDto>> CreateGroup(GroupRequest request)
        {
            GroupDetailDto group = await _groupService.CreateGroupAsync(request, User.GetUserId());

            // 201 Created, with a link to the new group
            return CreatedAtAction(nameof(GetGroup), new { id = group.Id }, group);
        }

        // PUT api/groups/5 (UC5)
        [HttpPut("{id:int}")]
        public async Task<ActionResult<GroupDetailDto>> UpdateGroup(int id, GroupRequest request)
        {
            return Ok(await _groupService.UpdateGroupAsync(id, request, User.GetUserId()));
        }

        // DELETE api/groups/5 (UC5)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            await _groupService.DeleteGroupAsync(id, User.GetUserId());
            return NoContent();
        }
    }
}