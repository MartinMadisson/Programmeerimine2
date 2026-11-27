using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    // Lõppkasutaja API. Nõuab sisselogimist (ApiControllerBase [Authorize]), aga mitte admin-rolli.
    // Iga toiming tuvastab kasutaja tokenist (IUserProvider) ja töötab ainult tema andmetega.
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ---------- Minu konto ----------

        [HttpGet("MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var result = await _mediator.Send(new MyProfileQuery());
            return Result(result);
        }

        [HttpPost("ChangeUsername")]
        public async Task<IActionResult> ChangeUsername([FromBody] ChangeUsernameCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // ---------- Avalik info (turniirid, mängud, edetabel) ----------

        [HttpGet("Tournaments")]
        public async Task<IActionResult> Tournaments([FromQuery] TournamentsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("UpcomingMatches")]
        public async Task<IActionResult> UpcomingMatches([FromQuery] UpcomingMatchesQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("MatchDetails")]
        public async Task<IActionResult> MatchDetails([FromQuery] MatchDetailsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("Leaderboard")]
        public async Task<IActionResult> Leaderboard([FromQuery] LeaderboardQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        // ---------- Minu ennustused ----------

        [HttpPost("PredictMatch")]
        public async Task<IActionResult> PredictMatch([FromBody] PredictMatchCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("ChangeMyPrediction")]
        public async Task<IActionResult> ChangeMyPrediction([FromBody] ChangeMyPredictionCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("CancelMyPrediction")]
        public async Task<IActionResult> CancelMyPrediction([FromQuery] CancelMyPredictionCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("MyPredictions")]
        public async Task<IActionResult> MyPredictions([FromQuery] MyPredictionsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("MyPredictionHistory")]
        public async Task<IActionResult> MyPredictionHistory([FromQuery] MyPredictionHistoryQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
