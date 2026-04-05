using Discounts.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Domain.Entities
{
    public class GlobalSetting : BaseEntity
    {
        public int BookingDurationMinutes { get; set; }
        public int MerchantEditPeriodHours { get; set; }
    }
}
