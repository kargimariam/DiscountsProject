using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Commands.RejectOffer
{
    public class RejectOfferValidator : AbstractValidator<RejectOfferCommand>
    {
        public RejectOfferValidator()
        {
            RuleFor(x => x.OfferId).GreaterThan(0);
            RuleFor(x => x.Reason).NotEmpty().MinimumLength(5)
                .WithMessage("Please provide a reason for rejection (at least 5 characters).");
        }
    }
}
