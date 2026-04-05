using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.System.Commands.UpdateSettings
{
    public class UpdateSettingsValidator : AbstractValidator<UpdateSettingsCommand>
    {
        public UpdateSettingsValidator()
        {
            RuleFor(x => x.BookingDurationMinutes)
                .InclusiveBetween(1, 1440)
                .WithMessage("Reservation time must be between 1 and 1440 minutes.");

            RuleFor(x => x.MerchantEditPeriodHours)
                .InclusiveBetween(1, 168)
                .WithMessage("Edit window must be between 1 and 168 hours.");
        }
    }
}
