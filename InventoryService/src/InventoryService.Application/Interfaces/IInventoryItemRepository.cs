using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Domain.Entities;

namespace InventoryService.Application.Interfaces
{
    public class PagedQueryResult
    {
        public List<InventoryItem> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }

    public interface IInventoryItemRepository
    {
        Task<InventoryItem?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken = default);

        Task<PagedQueryResult> GetPagedAsync(
            int? pageNumber,
            int? pageSize,
            string? category,
            bool? isActive,
            CancellationToken cancellationToken = default);

        Task AddAsync(InventoryItem item, CancellationToken cancellationToken = default);

        /// <summary>Persists changes made to a tracked entity (used for Update and Soft Delete).</summary>
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
