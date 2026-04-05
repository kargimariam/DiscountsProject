using Discounts.Application.Common.Interfaces;
using Discounts.Application.Offers.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Queries.GetMerchantSales
{
    public record GetMerchantSalesQuery(string MerchantId) : IRequest<List<MerchantSalesDto>>;

}
