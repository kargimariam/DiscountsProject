using Discounts.Domain.Common;
using Discounts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Domain.Entities
{
    public class Offer : BaseEntity
    {
        public string MerchantId { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Terms { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }

        public int TotalQuantity { get; set; }
        public int SoldQuantity { get; set; }
        public int AvailableQuantity { get; set; }

        public OfferStatus Status { get; set; } = OfferStatus.Pending;
        public string? RejectionReason { get; set; }
        public string? ModeratedBy { get; set; }
        public DateTime? ModeratedAt { get; set; }

        public DateTime EditableUntil { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
