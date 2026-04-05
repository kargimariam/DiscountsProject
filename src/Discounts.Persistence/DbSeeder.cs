using Discounts.Application.Auth;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using Discounts.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Persistence
{
    public class DbSeeder
    {
        public static async Task SeedAsync(UserManager<AppUser> users, RoleManager<IdentityRole> roles, AppDbContext context)
        {
            string[] roleNames = [AppRoles.Admin, AppRoles.Merchant, AppRoles.Customer];
            foreach (var roleName in roleNames)
            {
                if (!await roles.RoleExistsAsync(roleName))
                    await roles.CreateAsync(new IdentityRole(roleName));
            }

            var adminEmail = "admin@discounts.local";
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new AppUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await users.CreateAsync(admin, "Admin123!ChangeMe");
                await users.AddToRoleAsync(admin, AppRoles.Admin);
            }

            if (!context.GlobalSettings.Any())
            {
                context.GlobalSettings.Add(new GlobalSetting
                {
                    BookingDurationMinutes = 30,
                    MerchantEditPeriodHours = 24
                });
                await context.SaveChangesAsync();
            }

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Food & Drink", Description = "Restaurants and Cafes" },
                    new Category { Name = "Travel & Spa", Description = "Luxury and Relaxation" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Offers.Any())
            {
               
                var foodCat = await context.Categories.FirstAsync(c => c.Name == "Food & Drink");
                var travelCat = await context.Categories.FirstAsync(c => c.Name == "Travel & Spa");

                context.Offers.AddRange(
                    new Offer
                    {
                        MerchantId = admin.Id,
                        CategoryId = foodCat.Id,
                        Title = "Gourmet Pizza & Wine Deal",
                        Description = "Enjoy any large specialty pizza with a bottle of house wine.",
                        Terms = "Valid for dine-in only. Must be 18+.",
                        OriginalPrice = 60.00m,
                        DiscountedPrice = 29.99m,
                        TotalQuantity = 50,
                        AvailableQuantity = 50,
                        SoldQuantity = 0,
                        Status = OfferStatus.Approved,
                        StartsAt = DateTime.UtcNow,
                        EndsAt = DateTime.UtcNow.AddMonths(1),
                        EditableUntil = DateTime.UtcNow.AddHours(24),
                        CreatedAt = DateTime.UtcNow
                    },
                    new Offer
                    {
                        MerchantId = admin.Id,
                        CategoryId = travelCat.Id,
                        Title = "5-Star Spa Day Pass",
                        Description = "Full day access to sauna, pool, and a 60-minute massage.",
                        Terms = "Booking required 24h in advance.",
                        OriginalPrice = 120.00m,
                        DiscountedPrice = 55.00m,
                        TotalQuantity = 20,
                        AvailableQuantity = 20,
                        SoldQuantity = 0,
                        Status = OfferStatus.Approved,
                        StartsAt = DateTime.UtcNow,
                        EndsAt = DateTime.UtcNow.AddMonths(1),
                        EditableUntil = DateTime.UtcNow.AddHours(24),
                        CreatedAt = DateTime.UtcNow
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
