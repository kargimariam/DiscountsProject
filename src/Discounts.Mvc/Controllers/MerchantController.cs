using Discounts.Application.Categories.Queries.GetCategories;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Commands.CreateOffer;
using Discounts.Application.Offers.Commands.UpdateOffer;
using Discounts.Application.Offers.Dtos;
using Discounts.Application.Offers.Queries.GetMerchantDashboard;
using Discounts.Application.Offers.Queries.GetMerchantOffers;
using Discounts.Application.Offers.Queries.GetMerchantSales;
using Discounts.Application.Offers.Queries.GetOfferById;
using Discounts.Mvc.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Discounts.Mvc.Controllers
{
    [Authorize(Roles = "Merchant")]
    public class MerchantController : Controller
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public MerchantController(IMediator mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }

        public async Task<IActionResult> Index()
        {
            var offers = await _mediator.Send(new GetMerchantOffersQuery());

            var stats = await _mediator.Send(new GetMerchantDashboardQuery(_currentUser.UserId!));

            var model = new MerchantDashboardViewModel
            {
                Stats = stats,
                Offers = offers
            };


            return View(model);
        }

        public async Task<IActionResult> Sales()
        {
            var sales = await _mediator.Send(new GetMerchantSalesQuery(_currentUser.UserId!));
            return View(sales);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
          
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOfferCommand command)
        {
            try
            {
                await _mediator.Send(command);
                return RedirectToAction(nameof(Index));
            }
            catch (FluentValidation.ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            var categories = await _mediator.Send(new Discounts.Application.Categories.Queries.GetCategories.GetCategoriesQuery());
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");
            return View(command);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var offerDto = await _mediator.Send(new GetOfferByIdQuery(id));


            var command = new UpdateOfferCommand
            {
                Id = offerDto.Id,
                Title = offerDto.Title,
                Description = offerDto.Description,
                Terms = offerDto.Terms,
                DiscountedPrice = offerDto.DiscountedPrice
            };

            return View(command);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateOfferCommand command)
        {
            try
            {
                await _mediator.Send(command);
                return RedirectToAction(nameof(Index));
            }
            catch (Discounts.Application.Common.Exceptions.BusinessException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (FluentValidation.ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred.");
            }

            return View(command);
        }
    }
   
}
