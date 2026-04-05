using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Commands.RejectOffer
{
    public record RejectOfferCommand(int OfferId, string Reason) : IRequest;
}
