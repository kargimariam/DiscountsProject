using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface IReservationRepository
    {
        Task AddAsync(Reservation reservation, CancellationToken ct);
        Task<int> GetActiveReservedQuantityAsync(int offerId, CancellationToken ct);
        Task<Reservation?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<Reservation>> GetByCustomerIdAsync(string userId, CancellationToken ct);
        Task<List<Reservation>> GetExpiredActiveReservationsAsync(DateTime now, CancellationToken ct);
    }
}
