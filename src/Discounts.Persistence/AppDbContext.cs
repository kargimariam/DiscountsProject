using Discounts.Application.Common.Interfaces;
using Discounts.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Discounts.Persistence.Identity;


namespace Discounts.Persistence
{
    public class AppDbContext : IdentityDbContext<Persistence.Identity.AppUser>, IApplicationDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<GlobalSetting> GlobalSettings => Set<GlobalSetting>();

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Offer>().HasQueryFilter(o => !o.IsDeleted);
            builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<Reservation>().HasQueryFilter(r => !r.IsDeleted);

            builder.Entity<Offer>().Property(o => o.OriginalPrice).HasPrecision(18, 2);
            builder.Entity<Offer>().Property(o => o.DiscountedPrice).HasPrecision(18, 2);
            builder.Entity<Purchase>().Property(p => p.TotalPaid).HasPrecision(18, 2);
            builder.Entity<Purchase>().HasQueryFilter(p => !p.IsDeleted); // Add this
            builder.Entity<Coupon>().HasQueryFilter(c => !c.IsDeleted);

            builder.Entity<Coupon>()
                .HasIndex(c => c.Code)
                .IsUnique();

            builder.Entity<Reservation>()
                .HasIndex(r => new { r.OfferId, r.Status, r.ExpiresAt });

            builder.Entity<Offer>()
                .HasIndex(o => new { o.Status, o.EndsAt });

        }
    }
}