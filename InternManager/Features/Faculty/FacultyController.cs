using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using InternManager.Features.Faculty.GetDashboard;
using Microsoft.AspNetCore.Authorization;

namespace InternManager.Features.Faculty
{
    [Route("api/faculty")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FacultyController(IMediator mediator)
        {
            _mediator = mediator;
        }
            

        [HttpGet]
        [Authorize(Policy = "khoa")]
        public async Task<IActionResult> GetDashboardFaculty([FromQuery] GetDashboardFacultyQuery request ,CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
