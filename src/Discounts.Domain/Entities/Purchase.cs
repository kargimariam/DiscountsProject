using Discounts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Domain.Entities
{
    public class Purchase : BaseEntity
    {
        public int? ReservationId { get; set; }
        public int OfferId { get; set; }
        public Offer Offer { get; set; } = default!;
        public string CustomerId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalPaid { get; set; }
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Coupon> Coupons { get; set; } = new List<Coupon>();
    }
}
