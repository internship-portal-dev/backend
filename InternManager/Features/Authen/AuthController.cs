using InternManager.Common.SharedLogic;
using InternManager.Features.Authen.GetToken;
using InternManager.Features.Authen.Login;
using InternManager.Features.Authen.Logout;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Authen
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> GetToken(GetTokenCommand request,CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);            

            return Ok(x);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPost]
        public async Task<IActionResult> Logout(LogoutCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}
