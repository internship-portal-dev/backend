using InternManager.Features.Apartment.GetDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InternManager.Features.Apartment
{
    [Route("api/apartment")]
    [ApiController]
    public class ApartmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApartmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-dashboard-apartment")]
        [Authorize(Policy = "donvi")]
        public async Task<IActionResult> GetDashboardApartment([FromQuery] GetDashboardQuery request ,CancellationToken cancellation)
        {
            var x = await _mediator.Send(request, cancellation);
            return Ok(x);
        }
    }
}
