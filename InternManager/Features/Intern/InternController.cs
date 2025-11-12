using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InternManager.Features.Intern.GetStudents;
using InternManager.Features.Intern.GetDetailsIntern;
using Microsoft.AspNetCore.Authorization;
using InternManager.Features.Intern.GetInternStats;
using InternManager.Features.Intern.CompleteEarly;
using InternManager.Features.Intern.TimeKeeping;
using InternManager.Features.Intern.SearchInters;
using InternManager.Features.Intern.ExportIntern;
using InternManager.Features.Intern.AssignDepartment;

namespace InternManager.Features.Student
{
    [Route("api/intern")]
    [ApiController]
    public class InternController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InternController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-profile")]
        [Authorize(Policy = "sinhvien")]
        public async Task<IActionResult> GetMeIntern(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new GetProfileQuery() ,cancellationToken);
            return Ok(x);
        }

        [HttpGet("get-details-intern")]
        [Authorize(Policy = "giamsat")]
        public async Task<IActionResult> GetDetailsIntern([FromQuery] GetDetailInternQuery request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpGet("get-stats")]
        [Authorize(Policy = "giamsat")]
        public async Task<IActionResult> GetStats([FromQuery] GetInternStatsQuery request , CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPatch("complete-early")]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> CompleteEarly([FromBody] CompleteEarlyCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPost("timekeeping")]
        [Authorize(Policy = "giamsat")]
        public async Task<IActionResult> Timekeeping([FromBody] TimekeepingCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpGet("filter-intern")]
        [Authorize(Policy = "giamsat")]
        public async Task<IActionResult> SearchInterns([FromQuery] FilterInternsQuery request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpGet("export")]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> ExportInterns([FromQuery] ExportInternQuery request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return File(x, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "danh-sach-thuc-tap-sinh.xlsx");
        }


        [HttpGet("assign-department")]
        [Authorize(Policy = "khoa")]
        public async Task<IActionResult> AssignDepartment(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new AssignDepartmentQuery(), cancellationToken);
            return Ok(x);
        }
    }
}
