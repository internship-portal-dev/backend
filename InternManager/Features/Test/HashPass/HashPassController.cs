using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace InternManager.Features.Test.HashPass
{
    [Route("api/[controller]")]
    [ApiController]
    public class HashPassController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HashPassController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("HashPass")]
        [AllowAnonymous]
        public async Task<IActionResult> HashPass(HashPassCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
