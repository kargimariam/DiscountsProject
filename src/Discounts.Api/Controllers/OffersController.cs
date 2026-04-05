using Asp.Versioning;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Commands.CreateOffer;
using Discounts.Application.Offers.Commands.UpdateOffer;
using Discounts.Application.Offers.Queries.GetMerchantDashboard;
using Discounts.Application.Offers.Queries.GetMerchantOffers;
using Discounts.Application.Offers.Queries.GetMerchantSales;
using Discounts.Application.Offers.Queries.GetOfferById;
using Discounts.Application.Offers.Queries.GetPublicOffers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public OffersController(IMediator mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublicOffers(
            [FromQuery] int? categoryId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            CancellationToken ct)
        {
            var result = await _mediator.Send(new GetPublicOffersQuery(categoryId, minPrice, maxPrice), ct);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            return Ok(await _mediator.Send(new GetOfferByIdQuery(id), ct));
        }

        [HttpPost]
        [Authorize(Roles = "Merchant")]
        public async Task<IActionResult> Create(CreateOfferCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Merchant")]
        public async Task<IActionResult> Update(int id, UpdateOfferCommand command, CancellationToken ct)
        {
            if (id != command.Id)
                return BadRequest("Route id does not match command id.");

            await _mediator.Send(command, ct);
            return NoContent();
        }

        [HttpGet("my-offers")]
        [Authorize(Roles = "Merchant")]
        public async Task<IActionResult> GetMyOffers(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetMerchantOffersQuery(), ct);
            return Ok(result);
        }

        [HttpGet("my-dashboard")]
        [Authorize(Roles = "Merchant")]
        public async Task<IActionResult> GetMyDashboard(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetMerchantDashboardQuery(_currentUser.UserId!), ct);
            return Ok(result);
        }

        [HttpGet("my-sales")]
        [Authorize(Roles = "Merchant")]
        public async Task<IActionResult> GetMySales(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetMerchantSalesQuery(_currentUser.UserId!), ct);
            return Ok(result);
        }
    }
}
