using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Extensions;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Controllers
{
    // a group's rounds (nested under the group)
    [ApiController]
    [Authorize]
    [Route("api/groups/{groupId:int}/rounds")]
    public class RoundsController : ControllerBase
    {
        private readonly IRoundService _roundService;

        public RoundsController(IRoundService roundService)
        {
            _roundService = roundService;
        }

        // GET api/groups/1/rounds (UC10)
        [HttpGet]
        public async Task<ActionResult<List<RoundDto>>> GetRounds(int groupId)
        {
            return Ok(await _roundService.GetRoundsAsync(groupId, User.GetUserId()));
        }

        // GET api/groups/1/rounds/current (UC10)
        [HttpGet("current")]
        public async Task<ActionResult<RoundStatusDto>> GetCurrentRound(int groupId)
        {
            return Ok(await _roundService.GetCurrentRoundAsync(groupId, User.GetUserId()));
        }
        // POST api/rounds/3/payout (UC13)
        // "~/" starts the route from the root instead of the controller's groups/{groupId}/rounds
        [HttpPost("~/api/rounds/{roundId:int}/payout")]
        public async Task<ActionResult<PayoutResultDto>> PayOut(int roundId)
        {
            return Ok(await _roundService.PayOutAsync(roundId, User.GetUserId()));
        }
        // GET api/groups/1/summary (UC14)
        [HttpGet("~/api/groups/{groupId:int}/summary")]
        public async Task<ActionResult<GroupReportDto>> GetSummary(int groupId)
        {
            return Ok(await _roundService.GetSummaryAsync(groupId, User.GetUserId()));
        }
    }
}