using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces
{
    public interface IReservationService
    {
        Task CleanupExpiredItemsAsync(CancellationToken ct);
    }
}
