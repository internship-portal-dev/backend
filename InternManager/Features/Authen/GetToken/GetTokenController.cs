using InternManager.Common.SharedLogic;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Authen.GetToken
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetTokenController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetTokenController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("GetToken")]
        [AllowAnonymous]
        [Tags("Authen")]
        public async Task<IActionResult> GetToken(GetTokenCommand request,CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);            

            return Ok(x);
        }
    }
}
