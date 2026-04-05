using Asp.Versioning;
using Discounts.Application.Reservations.Commands.CompletePurchase;
using Discounts.Application.Reservations.Commands.CreateReservation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Discounts.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Customer")]
    public class ReservationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReservationsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(CreateReservationCommand command, CancellationToken ct)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _mediator.Send(command , ct);
            return Ok(result);
        }

        [HttpPatch("{id}/purchase")]
        public async Task<IActionResult> Purchase(int id, CancellationToken ct)
        {
            var code = await _mediator.Send(new CompletePurchaseCommand(id), ct);
            return Ok(new { CouponCode = code, Message = "Purchase successful!" });
        }
    }
}
