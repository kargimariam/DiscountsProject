using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Commands.UpdateOffer
{
    public record UpdateOfferCommand : IRequest
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Terms { get; init; } = string.Empty;
        public decimal DiscountedPrice { get; init; }
    }
}
