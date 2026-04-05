using Discounts.Application.Common.Interfaces;
using Discounts.Application.Coupons.Dtos;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Application.Coupons.Queries.GetMyCoupons
{
    public record GetMyCouponsQuery : IRequest<List<MyCouponDto>>;

}
