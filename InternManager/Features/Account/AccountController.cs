using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InternManager.Features.Account.AddSupervisor;
using InternManager.Features.Account.ChangeInfo;
using InternManager.Features.Account.AddLecturer;

namespace InternManager.Features.Account
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-supervisor")]
        [Authorize(Policy="donvi")]
        public async Task<IActionResult> AddSupervisor([FromBody] AddSupervisorCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }

        [HttpPost("change-info")]
        [Authorize(Policy = "sinhvien")]
        public async Task<IActionResult> ChangeInfo([FromBody] ChangeInfoCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }

        [HttpPost("add-lecturer")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> AddLecturer([FromBody] AddLecturerCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
