using Discounts.Application.Categories.Dtos;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) => _context = context;

        public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto(c.Id, c.Name))
                .ToListAsync(ct);
        }

        public async Task<Category?> GetByIdAsync(int id, CancellationToken ct)
             => await _context.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task AddAsync(Category category, CancellationToken ct)
            => await _context.Categories.AddAsync(category, ct);

        public async Task<bool> ExistsAsync(int id, CancellationToken ct)
        {
            return await _context.Categories.AnyAsync(x => x.Id == id && !x.IsDeleted, ct);
        }
    }
}
