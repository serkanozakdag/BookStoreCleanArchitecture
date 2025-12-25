using BookStore.Application.Features.Authentication.Commands.Login;
using BookStore.Application.Features.Authentication.Commands.Refresh;
using BookStore.Application.Features.Authentication.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Presentation.Controllers
{
    [ApiController]
    [Route("api/authentication")]
    public class AuthController : ControllerBase
    {
        public readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> RegisterUserAsync([FromBody] RegisterCommand registerCommand)
        {
            var result = await _mediator.Send(registerCommand);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }
                return BadRequest(ModelState);
            }

            return StatusCode(201);
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginCommand loginCommand)
        {
            var tokenDto = await _mediator.Send(loginCommand);

            if (tokenDto is null)
                return Unauthorized();
            return Ok(tokenDto);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshAsync([FromBody] RefreshCommand refreshCommand)
        {
            var refreshDtoReturn = await _mediator.Send(refreshCommand);

            return Ok(refreshDtoReturn);
        }
    }
}
