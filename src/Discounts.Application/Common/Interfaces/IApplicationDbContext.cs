using Discounts.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Offer> Offers { get; }
        DbSet<Category> Categories { get; }
        DbSet<Reservation> Reservations { get; }
        DbSet<Purchase> Purchases { get; }
        DbSet<Coupon> Coupons { get; }
        DbSet<GlobalSetting> GlobalSettings { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
