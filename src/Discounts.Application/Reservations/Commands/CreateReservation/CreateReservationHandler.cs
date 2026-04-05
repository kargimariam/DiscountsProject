using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Commands.CreateOffer;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Discounts.Application.Reservations.Commands.CreateReservation
{

    public class CreateReservationHandler : IRequestHandler<CreateReservationCommand, int>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly IReservationRepository _reservationRepo;
        private readonly IGlobalSettingsRepository _settingsRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CreateReservationHandler> _logger;

        public CreateReservationHandler(
            IOfferRepository offerRepo,
            IReservationRepository reservationRepo,
            IGlobalSettingsRepository settingsRepo,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork,
            ILogger<CreateReservationHandler> logger)
        {
            _offerRepo = offerRepo;
            _reservationRepo = reservationRepo;
            _settingsRepo = settingsRepo;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<int> Handle(CreateReservationCommand request, CancellationToken ct)
        {
            var customerId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(customerId)) throw new UnauthorizedException("Log in to book.");

            if (request.Quantity <= 0)
                throw new BusinessException("Quantity must be at least 1.");

            var offer = await _offerRepo.GetByIdAsync(request.OfferId, ct);
            if (offer == null) throw new NotFoundException(nameof(Offer), request.OfferId);

            if (DateTime.UtcNow > offer.EndsAt)
                throw new BusinessException("This offer has expired.");

            if (offer.Status != OfferStatus.Approved)
                throw new BusinessException("Offer is not approved.");

            if (offer.AvailableQuantity < request.Quantity)
                throw new BusinessException($"Only {offer.AvailableQuantity} left.");

            offer.AvailableQuantity -= request.Quantity;

            var settings = await _settingsRepo.GetAsync(ct);
            var duration = settings?.BookingDurationMinutes ?? 30;

            var reservation = new Reservation
            {
                OfferId = request.OfferId,
                CustomerId = customerId,
                Quantity = request.Quantity,
                ExpiresAt = DateTime.UtcNow.AddMinutes(duration),
                Status = ReservationStatus.Active
            };

            await _reservationRepo.AddAsync(reservation, ct);
            try
            {
                await _unitOfWork.SaveChangesAsync(ct);

                _logger.LogInformation("CUSTOMER EVENT: Customer {UserId} reserved {Quantity} units of Offer {OfferId}",
              customerId, request.Quantity, request.OfferId);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new BusinessException("Someone else just took the last coupons. Please try again.");
            }

            return reservation.Id;
        }
    }
}
