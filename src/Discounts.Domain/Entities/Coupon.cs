using Discounts.Domain.Common;
using Discounts.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Domain.Entities
{
    public class Coupon : BaseEntity
    {
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; } = default!;

        public int OfferId { get; set; } 
        public string CustomerId { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        public CouponStatus Status { get; set; } = CouponStatus.Active;
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
