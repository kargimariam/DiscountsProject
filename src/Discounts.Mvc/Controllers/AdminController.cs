using Discounts.Application.Categories.Commands.CreateCategory;
using Discounts.Application.Categories.Commands.DeleteCategory;
using Discounts.Application.Categories.Queries.GetCategories;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Commands.ApproveOffer;
using Discounts.Application.Offers.Commands.RejectOffer;
using Discounts.Application.System.Commands.UpdateSettings;
using Discounts.Application.System.Queries.GetSettings;
using Discounts.Application.Users.Queries.GetUsers;
using Discounts.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Mvc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IIdentityService _identityService;

        public AdminController(IMediator mediator, IApplicationDbContext context, ICurrentUserService currentUser, IIdentityService identityService)
        {
            _mediator = mediator;
            _context = context;
            _currentUser = currentUser;
            _identityService = identityService;
        }

        public async Task<IActionResult> Moderation()
        {
            var pendingOffers = await _context.Offers
                .Where(o => o.Status == Domain.Enums.OfferStatus.Pending)
                .ToListAsync();
            return View(pendingOffers);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            await _mediator.Send(new ApproveOfferCommand(id, _currentUser.UserId!));
            return RedirectToAction(nameof(Moderation));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            try
            {
                await _mediator.Send(new RejectOfferCommand(id, reason));
                return RedirectToAction(nameof(Moderation));
            }
            catch (FluentValidation.ValidationException ex)
            {
                TempData["ModerationError"] = ex.Errors.First().ErrorMessage;
                return RedirectToAction(nameof(Moderation));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            var current = await _mediator.Send(new GetSettingsQuery());

            var model = new UpdateSettingsCommand
            {
                BookingDurationMinutes = current.BookingDurationMinutes,
                MerchantEditPeriodHours = current.MerchantEditPeriodHours
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Settings(UpdateSettingsCommand command)
        {
            try
            {
                await _mediator.Send(command);
                TempData["Success"] = "Settings updated successfully!";
                return RedirectToAction(nameof(Settings));
            }
            catch (FluentValidation.ValidationException ex)
            {
                ModelState.AddModelError("", ex.Errors.First().ErrorMessage);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred: " + ex.Message);
            }
            return View(command);
        }

        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var list = await _mediator.Send(new GetCategoriesQuery());
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
        {
            await _mediator.Send(command);
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                await _mediator.Send(new DeleteCategoryCommand(id));
            }
            catch (Exception ex)
            {
                TempData["CategoryError"] = ex.Message;
            }
            return RedirectToAction(nameof(Categories));
        }
        public async Task<IActionResult> Users()
        {
            var users = await _mediator.Send(new GetUsersQuery());
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleBlock(string userId)
        {
            await _identityService.ToggleUserBlockAsync(userId);
            return RedirectToAction(nameof(Users));
        }

      
        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var users = await _identityService.GetUsersAsync();
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            return View(user);
        }

       
        [HttpPost]
        public async Task<IActionResult> EditUser(string id, string email, string role)
        {
            if (role == "Admin")
            {
                TempData["CategoryError"] = "Unauthorized role assignment.";
                return RedirectToAction(nameof(Users));
            }

            await _identityService.UpdateUserAsync(id, email, role);
            return RedirectToAction(nameof(Users));
        }

        [HttpGet]
        public IActionResult CreateUser() => View();

        [HttpPost]
        public async Task<IActionResult> CreateUser(string email, string password, string role)
        {
            if (role == "Admin")
            {
                ModelState.AddModelError("", "You are not authorized to create Administrator accounts.");
                return View();
            }

            var (success, errors) = await _identityService.RegisterAsync(email, password, role);

            if (success)
            {
                TempData["Success"] = $"Successfully created new {role}: {email}";
                return RedirectToAction(nameof(Users));
            }

            foreach (var error in errors)
            {
                ModelState.AddModelError("", error);
            }

            return View();
        }

    }
}
