using Discounts.Application.Coupons.Queries.GetMyCoupons;
using Discounts.Application.Offers.Queries.GetOfferById;
using Discounts.Application.Offers.Queries.GetPublicOffers;
using Discounts.Application.Reservations.Commands.CompletePurchase;
using Discounts.Application.Reservations.Commands.CreateReservation;
using Discounts.Application.System.Queries.GetSettings;
using Discounts.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Discounts.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IMediator _mediator;
    public HomeController(IMediator mediator) => _mediator = mediator;

    public async Task<IActionResult> Index(int? CategoryId, decimal? MaxPrice)
    {
        var query = new GetPublicOffersQuery(CategoryId, null, MaxPrice);
        var offers = await _mediator.Send(query);

        return View(offers);
    }

    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> MyCoupons()
    {
        var coupons = await _mediator.Send(new GetMyCouponsQuery());
        return View(coupons);
    }

    [HttpGet]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ConfirmPurchase(int id)
    {
        var settings = await _mediator.Send(new GetSettingsQuery());

        ViewBag.Duration = settings.BookingDurationMinutes;

        return View(id);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> FinalizePurchase(int reservationId)
    {
        await _mediator.Send(new CompletePurchaseCommand(reservationId));
        return RedirectToAction("MyCoupons");
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Reserve(int offerId, int quantity)
    {
        var command = new CreateReservationCommand
        {
            OfferId = offerId,
            Quantity = quantity
        };

        var reservationId = await _mediator.Send(command);

        return RedirectToAction("ConfirmPurchase", new { id = reservationId });
    }

    public async Task<IActionResult> Details(int id)
    {
        var offer = await _mediator.Send(new GetOfferByIdQuery(id));
        return View(offer);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> BuyDirectly(int offerId, int quantity)
    {
        var reservationId = await _mediator.Send(new CreateReservationCommand
        {
            OfferId = offerId,
            Quantity = quantity
        });

        await _mediator.Send(new CompletePurchaseCommand(reservationId));

        TempData["Success"] = "Deal claimed successfully! Your coupon is below.";

        return RedirectToAction("MyCoupons");
    }
}