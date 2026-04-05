using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Dtos
{
    public record OfferDto(
        int Id,
        string Title,
        string Status,
        decimal DiscountedPrice,
        int TotalQuantity,
        int AvailableQuantity,
        int SoldQuantity,
        DateTime EndsAt,
        string Description,
        string Terms,
        DateTime EditableUntil
 );
}
