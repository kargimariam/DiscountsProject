using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Commands.ApproveOffer
{
    public record ApproveOfferCommand(int Id, string AdminId) : IRequest<Unit>;
}
