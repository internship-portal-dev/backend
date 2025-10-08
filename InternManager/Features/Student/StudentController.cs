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
        [Authorize]
        public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
        {
            var x = await _mediator.Send(cancellationToken);
            return Ok(x);
        }
    }
}
