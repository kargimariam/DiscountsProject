using Asp.Versioning;
using Discounts.Application.Categories.Commands.CreateCategory;
using Discounts.Application.Categories.Commands.DeleteCategory;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Commands.ApproveOffer;
using Discounts.Application.Offers.Commands.RejectOffer;
using Discounts.Application.System.Commands.UpdateSettings;
using Discounts.Application.System.Queries.GetSettings;
using Discounts.Application.Users.Queries.GetUsers;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Api.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;
        private readonly IIdentityService _identityService;
        private readonly IApplicationDbContext _context;

        public AdminController(IMediator mediator, ICurrentUserService currentUser, IIdentityService identityService, IApplicationDbContext context)
        {
            _mediator = mediator;
            _currentUser = currentUser;
            _identityService = identityService;
            _context = context;
        }

        [HttpGet("offers/pending")]
        public async Task<IActionResult> GetPendingOffers(CancellationToken ct)
        {
            var pendingOffers = await _context.Offers
                .Where(o => o.Status == OfferStatus.Pending)
                .ToListAsync(ct);
            return Ok(pendingOffers);
        }

        [HttpPatch("offers/{id}/approve")]
        public async Task<IActionResult> Approve(int id, CancellationToken ct)
        {
            await _mediator.Send(new ApproveOfferCommand(id, _currentUser.UserId!), ct);
            return NoContent();
        }

        [HttpPatch("offers/{id}/reject")]
        public async Task<IActionResult> Reject(int id, [FromBody] string reason, CancellationToken ct)
        {
            await _mediator.Send(new RejectOfferCommand(id, reason), ct);
            return NoContent();
        }


        [HttpGet("settings")]
        public async Task<IActionResult> GetSettings(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetSettingsQuery(), ct);
            return Ok(result);
        }

        [HttpPut("settings")]
        public async Task<IActionResult> UpdateSettings(UpdateSettingsCommand command, CancellationToken ct)
        {
            await _mediator.Send(command, ct);
            return NoContent();
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory(CreateCategoryCommand command, CancellationToken ct)
        {
            var id = await _mediator.Send(command, ct);
            return Created("", new { Id = id });
        }

        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteCategoryCommand(id), ct);
            return NoContent();
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers(CancellationToken ct)
        {
            return Ok(await _mediator.Send(new GetUsersQuery(), ct));
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken ct)
        {
            var (success, errors) = await _identityService.RegisterAsync(request.Email, request.Password, request.Role);

            if (!success)
                return BadRequest(new { Errors = errors });

            return Created("", new { Message = $"Successfully created new {request.Role}: {request.Email}" });
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserRequest request, CancellationToken ct)
        {
            var result = await _identityService.UpdateUserAsync(id, request.Email, request.Role);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("users/{id}/toggle-block")]
        public async Task<IActionResult> ToggleBlock(string id, CancellationToken ct)
        {
            var result = await _identityService.ToggleUserBlockAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }

    public record CreateUserRequest(string Email, string Password, string Role);
    public record UpdateUserRequest(string Email, string Role);
}
