using MediatR;

namespace Discounts.Application.Reservations.Commands.CompletePurchase
{
    public record CompletePurchaseCommand(int ReservationId) : IRequest<string>; 
}
