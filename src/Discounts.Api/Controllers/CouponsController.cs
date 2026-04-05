using Discounts.Application.Coupons.Queries.GetMyCoupons;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace Discounts.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CouponsController : ControllerBase 
    {
        private readonly IMediator _mediator;

        public CouponsController(IMediator mediator) 
        {
            _mediator = mediator;
        }

        [HttpGet("my-coupons")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyCoupons(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetMyCouponsQuery(), ct);
            return Ok(result);
        }
    }
}