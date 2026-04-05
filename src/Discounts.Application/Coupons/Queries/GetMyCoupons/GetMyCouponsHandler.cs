using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Coupons.Dtos;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.Coupons.Queries.GetMyCoupons
{
    public class GetMyCouponsHandler : IRequestHandler<GetMyCouponsQuery, List<MyCouponDto>>
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly ICurrentUserService _currentUser;

        public GetMyCouponsHandler(
             IReservationRepository reservationRepo,
             ICouponRepository couponRepo,
             ICurrentUserService currentUser)
        {
            _reservationRepo = reservationRepo;
            _couponRepo = couponRepo;
            _currentUser = currentUser;
        }


        public async Task<List<MyCouponDto>> Handle(GetMyCouponsQuery request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;

            var reservations = await _reservationRepo.GetByCustomerIdAsync(userId!, ct);

            var result = new List<MyCouponDto>();

            foreach (var r in reservations)
            {
                string code = "-";

                if (r.Status == ReservationStatus.Completed)
                {
                    code = await _couponRepo.GetCodeByReservationIdAsync(r.Id, ct) ?? "-";
                }

                result.Add(new MyCouponDto(
                    r.Id,
                    r.Offer.Title,
                    code,
                    r.Status.ToString(),
                    r.ExpiresAt,
                    r.Quantity
                ));
            }

            return result;
        }
    }
}
