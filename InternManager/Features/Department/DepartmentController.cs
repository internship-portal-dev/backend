using InternManager.Features.department.GetDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.department
{
    [Route("api/department")]
    [ApiController]
    public class departmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public departmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> GetDashboarddepartment([FromQuery] GetDashboarddepartmentQuery request ,CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
