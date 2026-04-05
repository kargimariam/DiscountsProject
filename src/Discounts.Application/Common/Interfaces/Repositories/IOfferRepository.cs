using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface IOfferRepository
    {
        
        Task AddAsync(Offer offer, CancellationToken ct);
        Task<Offer?> GetByIdAsync(int id, CancellationToken ct); 
        Task<Offer?> GetByIdReadAsync(int id, CancellationToken ct);
        Task<List<Offer>> GetByMerchantIdAsync(string merchantId, CancellationToken ct);
        Task<List<Offer>> GetPublicOffersAsync(int? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken ct);
        Task<List<Offer>> GetExpiredApprovedOffersAsync(DateTime now, CancellationToken ct);

    }
}
