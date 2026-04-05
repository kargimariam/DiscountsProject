using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Persistence.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _context;
        public ReservationRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Reservation reservation, CancellationToken ct)
            => await _context.Reservations.AddAsync(reservation, ct);

        public async Task<int> GetActiveReservedQuantityAsync(int offerId, CancellationToken ct)
        {
            return await _context.Reservations
                .AsNoTracking()
                .Where(r => r.OfferId == offerId && r.Status == ReservationStatus.Active)
                .SumAsync(r => r.Quantity, ct);
        }

        public async Task<Reservation?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Reservations
                .Include(r => r.Offer)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }
        public async Task<List<Reservation>> GetByCustomerIdAsync(string userId, CancellationToken ct)
        {
            return await _context.Reservations
                .Include(r => r.Offer)
                .Where(r => r.CustomerId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(ct);
        }
        public async Task<List<Reservation>> GetExpiredActiveReservationsAsync(DateTime now, CancellationToken ct)
        {
            return await _context.Reservations
                .Include(r => r.Offer)
                .Where(r => r.Status == ReservationStatus.Active && r.ExpiresAt < now)
                .ToListAsync(ct);
        }
    }
}
