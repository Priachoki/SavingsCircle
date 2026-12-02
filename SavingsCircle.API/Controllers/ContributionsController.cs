using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Extensions;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Controllers
{
    // recording, correcting and deleting payments
    [ApiController]
    [Authorize]
    [Route("api")]
    public class ContributionsController : ControllerBase
    {
        private readonly IContributionService _contributionService;

        public ContributionsController(IContributionService contributionService)
        {
            _contributionService = contributionService;
        }

        // POST api/rounds/3/contributions (UC11)
        [HttpPost("rounds/{roundId:int}/contributions")]
        public async Task<ActionResult<ContributionDto>> Record(int roundId, RecordContributionRequest request)
        {
            ContributionDto contribution = await _contributionService.RecordAsync(roundId, request, User.GetUserId());
            return StatusCode(StatusCodes.Status201Created, contribution);
        }

        // PUT api/contributions/12 (UC12)
        [HttpPut("contributions/{id:int}")]
        public async Task<ActionResult<ContributionDto>> Update(int id, UpdateContributionRequest request)
        {
            return Ok(await _contributionService.UpdateAsync(id, request, User.GetUserId()));
        }

        // DELETE api/contributions/12 (UC12)
        [HttpDelete("contributions/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _contributionService.DeleteAsync(id, User.GetUserId());
            return NoContent();
        }
        // GET api/me/contributions (UC14)
        [HttpGet("me/contributions")]
        public async Task<ActionResult<List<MyContributionDto>>> GetMine()
        {
            return Ok(await _contributionService.GetMyContributionsAsync(User.GetUserId()));
        }
    }
}