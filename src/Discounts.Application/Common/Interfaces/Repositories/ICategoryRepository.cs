using Discounts.Application.Categories.Dtos;
using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetAllAsync(CancellationToken ct);
        Task<Category?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(Category category, CancellationToken ct);
        Task<bool> ExistsAsync(int id, CancellationToken ct);
    }
}
