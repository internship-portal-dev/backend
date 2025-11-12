using InternManager.Features.Organization.AddDepartment;
using InternManager.Features.Organization.GetStructure;
using InternManager.Features.Organization.AddFaculty;
using InternManager.Features.Organization.ChangeDepartment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Organization
{
    [Route("api/organization")]
    [ApiController]
    public class GetOrganizationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GetOrganizationController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("get-structure")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFormData(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(new GetFormDataQuery(), cancellationToken);
            return Ok(x);
        }

        [HttpPost("add-department")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> AddDepartmnet([FromBody] AddDepartmentCommand request ,CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPost("add-faculty")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> AddFaculty([FromBody] AddFacultyCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }

        [HttpPost("change-department")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> ChangeDepartment([FromBody] ChangeDepartmentCommand request, CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request, cancellationToken);
            return Ok(x);
        }
    }
}
