using InternManager.Features.ApplicationForm.GetApplicationForms;
using InternManager.Features.ApplicationForm.SubmitForm;
using InternManager.Features.Department.ApproveDepartment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternManager.Features.ApplicationForm.ApproveFaculty;

namespace InternManager.Features.ApplicationForm
{
    [Route("api/applicationform")]
    [ApiController]
    public class ApplicationFormController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationFormController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("submit")]
        [AllowAnonymous]
        public async Task<IActionResult> SubmitForm([FromBody] SubmitFormCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }

        [HttpGet("application-form")]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> GetApplicationForms([FromQuery] GetApplicationFormsQuery request , CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }

        [HttpPost("approve-department")]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> ApproveDepartment([FromBody] ApproveDepartmentCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }

        [HttpPost("approve-faculty")]
        [Authorize(Policy = "khoa")]
        public async Task<IActionResult> ApproveFaculty([FromBody] ApproveFacultyCommand request, CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
