using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Interfaces;
using InventoryService.Domain.Entities;
using InventoryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure.Repositories
{
    public class InventoryItemRepository : IInventoryItemRepository
    {
        private readonly AppDbContext _context;

        public InventoryItemRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<InventoryItem?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken = default)
        {
            return await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ItemId == itemId, cancellationToken);
        }

        public async Task<PagedQueryResult> GetPagedAsync(
            int? pageNumber,
            int? pageSize,
            string? category,
            bool? isActive,
            CancellationToken cancellationToken = default)
        {
            var query = _context.InventoryItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(x => x.Category == category);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            query = query.OrderBy(x => x.ItemName);

            var totalCount = await query.CountAsync(cancellationToken);

            // Pagination is optional per the spec: when no page params are supplied, return everything.
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                query = query
                    .Skip((pageNumber.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);
            }

            var items = await query.ToListAsync(cancellationToken);

            return new PagedQueryResult
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public async Task AddAsync(InventoryItem item, CancellationToken cancellationToken = default)
        {
            await _context.InventoryItems.AddAsync(item, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
