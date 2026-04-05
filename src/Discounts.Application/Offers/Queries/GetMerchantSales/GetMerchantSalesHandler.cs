using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Dtos;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Queries.GetMerchantSales
{
    public class GetMerchantSalesHandler : IRequestHandler<GetMerchantSalesQuery, List<MerchantSalesDto>>
    {
        private readonly ICouponRepository _couponRepo;
        public GetMerchantSalesHandler(ICouponRepository couponRepo) => _couponRepo = couponRepo;

        public async Task<List<MerchantSalesDto>> Handle(GetMerchantSalesQuery request, CancellationToken ct)
        {
            var coupons = await _couponRepo.GetMerchantSalesAsync(request.MerchantId, ct);

            return coupons.Select(c => new MerchantSalesDto(
                c.Purchase.Offer.Title,
                c.Purchase.CustomerId,
                c.Code,
                c.CreatedAt,
                c.Purchase.Quantity,
                c.Purchase.TotalPaid
            )).ToList();
        }
    }
}
