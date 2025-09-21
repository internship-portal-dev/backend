using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Authen.Logout
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogoutController : ControllerBase
    {
        private readonly IMediator _mediator;
        
        public LogoutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Logout")]
        [Tags("Authen")]
        public async Task<IActionResult> Logout(LogoutCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}
