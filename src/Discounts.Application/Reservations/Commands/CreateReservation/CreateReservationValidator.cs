using FluentValidation;


namespace Discounts.Application.Reservations.Commands.CreateReservation
{
    public class CreateReservationValidator : AbstractValidator<CreateReservationCommand>
    {
        public CreateReservationValidator()
        {
            RuleFor(x => x.OfferId).GreaterThan(0);
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("You must reserve at least 1 coupon.");
        }
    }
}
