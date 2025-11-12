using InternManager.Features.Seminar.AddSeminar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Seminar
{
    [Route("api/seminar")]
    [ApiController]
    public class SeminarController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SeminarController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-seminar")]
        [Authorize(Policy = "sinhvien")]
        public async Task<IActionResult> AddSeminar([FromBody] AddSeminarCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
