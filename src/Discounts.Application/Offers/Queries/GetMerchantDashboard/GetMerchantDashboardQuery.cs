using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Dtos;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Queries.GetMerchantDashboard
{
    public record GetMerchantDashboardQuery(string MerchantId) : IRequest<MerchantDashboardDto>;

}
