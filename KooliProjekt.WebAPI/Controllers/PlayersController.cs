using System.Threading.Tasks;
using KooliProjekt.Application.Features.Players;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace KooliProjekt.WebAPI.Controllers
{
    public class PlayersController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;
        public PlayersController(IMediator mediator) { _mediator = mediator; }

        [HttpGet("get/{id}")] 
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0) return NotFound();
            var result = await _mediator.Send(new GetPlayerQuery { Id = id });
            return Result(result);
        }

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] ListPlayersQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SavePlayerCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeletePlayerCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }
    }
}
