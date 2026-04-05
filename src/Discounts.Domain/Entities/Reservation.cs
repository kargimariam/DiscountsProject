using Discounts.Domain.Common;
using Discounts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Domain.Entities
{
    public class Reservation : BaseEntity
    {
        public int OfferId { get; set; }
        public Offer Offer { get; set; } = default!;
        public string CustomerId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime ExpiresAt { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Active;
    }
}
