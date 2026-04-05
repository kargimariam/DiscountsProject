using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using MediatR;


namespace Discounts.Application.Reservations.Commands.CompletePurchase
{
    public class CompletePurchaseHandler : IRequestHandler<CompletePurchaseCommand, string>
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IPurchaseRepository _purchaseRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public CompletePurchaseHandler(
            IReservationRepository reservationRepo,
            IPurchaseRepository purchaseRepo,
            ICouponRepository couponRepo,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser)
        {
            _reservationRepo = reservationRepo;
            _purchaseRepo = purchaseRepo;
            _couponRepo = couponRepo;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<string> Handle(CompletePurchaseCommand request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrEmpty(userId)) throw new UnauthorizedException("Login required.");

            var reservation = await _reservationRepo.GetByIdAsync(request.ReservationId, ct);

            if (reservation == null || reservation.CustomerId != userId)
                throw new NotFoundException("Reservation", request.ReservationId);

            if (reservation.Status != ReservationStatus.Active)
                throw new BusinessException("This reservation is no longer active.");

            if (DateTime.UtcNow > reservation.ExpiresAt)
                throw new BusinessException("Reservation has expired. The stock was returned to the pool.");

            var purchase = new Purchase
            {
                OfferId = reservation.OfferId,
                CustomerId = userId!,
                ReservationId = reservation.Id,
                Quantity = reservation.Quantity,
                TotalPaid = reservation.Quantity * reservation.Offer.DiscountedPrice,
                PurchasedAt = DateTime.UtcNow,
                 Coupons = new List<Coupon>()
            };

            var couponCode = $"DISC-{Guid.NewGuid().ToString()[..8].ToUpper()}";
            var coupon = new Coupon
            {
                OfferId = reservation.OfferId,
                CustomerId = userId!,
                Code = couponCode,
                Status = CouponStatus.Active,
                ExpiresAt = reservation.Offer.EndsAt
            };

            purchase.Coupons.Add(coupon);

            reservation.Status = ReservationStatus.Completed;
            reservation.Offer.SoldQuantity += reservation.Quantity;

            await _purchaseRepo.AddAsync(purchase, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return couponCode;
        }
    }
}
