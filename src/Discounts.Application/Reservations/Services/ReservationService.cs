using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Discounts.Application.Reservations.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IOfferRepository _offerRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReservationService> _logger;

        public ReservationService(
        IReservationRepository reservationRepo,
        IOfferRepository offerRepo,
        IUnitOfWork unitOfWork,
        ILogger<ReservationService> logger)
        {
            _reservationRepo = reservationRepo ?? throw new ArgumentNullException(nameof(reservationRepo));
            _offerRepo = offerRepo ?? throw new ArgumentNullException(nameof(offerRepo));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        public async Task CleanupExpiredItemsAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var expiredReservations = await _reservationRepo.GetExpiredActiveReservationsAsync(now, ct);
            if (expiredReservations == null) expiredReservations = new List<Discounts.Domain.Entities.Reservation>();

            if (expiredReservations.Any())
            {
                foreach (var res in expiredReservations)
                {
                    res.Status = ReservationStatus.Expired;
                    if (res.Offer != null)
                    {
                        res.Offer.AvailableQuantity += res.Quantity;
                        _logger.LogInformation("Restored {Qty} to Offer {Id}", res.Quantity, res.OfferId);
                    }
                }
            }
            var expiredOffers = await _offerRepo.GetExpiredApprovedOffersAsync(now, ct);
            if (expiredOffers == null) expiredOffers = new List<Discounts.Domain.Entities.Offer>();

            if ( expiredOffers.Any())
            {
                foreach (var offer in expiredOffers)
                {
                    offer.Status = OfferStatus.Expired;
                    _logger.LogInformation("Offer {OfferId} ('{Title}') has reached its end date and is now Expired.",
                        offer.Id, offer.Title);
                }
            }

            if (expiredReservations.Count > 0 || expiredOffers.Count > 0)
            {
                try
                {
                    await _unitOfWork.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Worker: Could not save changes. {Message}", ex.Message);
                }
            }
        }
    }
}
