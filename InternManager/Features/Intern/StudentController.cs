using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InternManager.Features.Student.GetProfile;
using InternManager.Features.Student.GetStudents;
using Microsoft.AspNetCore.Authorization;

namespace InternManager.Features.Student
{
    [Route("api/student")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(Policy = "sinhvien")]
        public async Task<IActionResult> GetMeIntern(GetProfileQuery request,CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(request ,cancellationToken);
            return Ok(x);
        }
    }
}
