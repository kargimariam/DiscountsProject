using Discounts.Application.Offers.Dtos;
using MediatR;


namespace Discounts.Application.Offers.Queries.GetPublicOffers
{
    public record GetPublicOffersQuery(
        int? CategoryId = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null) : IRequest<List<OfferDto>>;

}