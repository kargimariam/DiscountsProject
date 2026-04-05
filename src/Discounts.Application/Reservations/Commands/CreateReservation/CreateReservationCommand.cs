using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Reservations.Commands.CreateReservation
{
    public record CreateReservationCommand : IRequest<int>
    {
        public int OfferId { get; init; }
        public int Quantity { get; init; }

    }
}
