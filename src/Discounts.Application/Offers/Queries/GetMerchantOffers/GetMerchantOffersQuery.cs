using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.Offers.Queries.GetMerchantOffers
{
    public record GetMerchantOffersQuery : IRequest<List<OfferDto>>;

}