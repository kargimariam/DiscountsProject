using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Models
{
    public record GlobalSettingsDto(int BookingDurationMinutes, int MerchantEditPeriodHours);
}
