using MediatR;


namespace Discounts.Application.System.Commands.UpdateSettings
{
    public record UpdateSettingsCommand : IRequest
    {
        public int BookingDurationMinutes { get; init; }
        public int MerchantEditPeriodHours { get; init; }
    }
}
