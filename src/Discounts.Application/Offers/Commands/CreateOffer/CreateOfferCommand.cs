using MediatR;
using System.Text.Json.Serialization;

namespace Discounts.Application.Offers.Commands.CreateOffer
{
    public record CreateOfferCommand : IRequest<int>
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Terms { get; init; } = string.Empty;
        public decimal OriginalPrice { get; init; }
        public decimal DiscountedPrice { get; init; }
        public int CategoryId { get; init; }
        public int TotalQuantity { get; init; }
        public DateTime StartsAt { get; init; }
        public DateTime EndsAt { get; init; }
        
    }
}
