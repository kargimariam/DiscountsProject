using Discounts.Application.Offers.Dtos;
using Discounts.Domain.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Mappings
{
    public static class MappingConfig
    {
        public static void Configure()
        {
            TypeAdapterConfig<Coupon, MerchantSalesDto>.NewConfig()
                .Map(dest => dest.OfferTitle, src => src.Purchase.Offer.Title)
                .Map(dest => dest.Date, src => src.CreatedAt)
                .Map(dest => dest.Quantity, src => src.Purchase.Quantity)
                .Map(dest => dest.TotalPaid, src => src.Purchase.TotalPaid)
                .Map(dest => dest.CustomerEmail, src => src.Purchase.CustomerId);
        }
    }
}
