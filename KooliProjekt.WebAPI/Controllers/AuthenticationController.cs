using System.Threading.Tasks;
using KooliProjekt.Application.Features.Authentication;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class AuthenticationController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Ainus action, mida saab kutsuda ilma tokenita
        [HttpPost("authenticate")]
        [AllowAnonymous]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticateCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }

        // Registreeru kasutajaks: avalik (ei vaja tokenit)
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var response = await _mediator.Send(command);

            return Result(response);
        }
    }
}
