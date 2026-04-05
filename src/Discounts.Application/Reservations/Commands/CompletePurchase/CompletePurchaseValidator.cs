using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Reservations.Commands.CompletePurchase
{
    public class CompletePurchaseValidator : AbstractValidator<CompletePurchaseCommand>
    {
        public CompletePurchaseValidator()
        {
            RuleFor(x => x.ReservationId).GreaterThan(0);
        }
    }
}
