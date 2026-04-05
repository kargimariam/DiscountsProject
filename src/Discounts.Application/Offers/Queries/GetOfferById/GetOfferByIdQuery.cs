using Discounts.Application.Offers.Dtos;
using MediatR;

namespace Discounts.Application.Offers.Queries.GetOfferById
{
    public record GetOfferByIdQuery(int Id) : IRequest<OfferDto>;
}
