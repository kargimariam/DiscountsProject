using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Commands.CreateOffer
{
    public class CreateOfferValidator : AbstractValidator<CreateOfferCommand>
    {
        public CreateOfferValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
            RuleFor(x => x.OriginalPrice).GreaterThan(0);
            RuleFor(x => x.DiscountedPrice).LessThan(x => x.OriginalPrice);
            RuleFor(x => x.TotalQuantity).GreaterThan(0);
        }
    }
}
