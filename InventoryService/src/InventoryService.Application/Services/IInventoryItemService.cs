using System;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.DTOs;

namespace InventoryService.Application.Services
{
    public interface IInventoryItemService
    {
        Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken = default);

        Task<ItemResponse> GetByIdAsync(Guid itemId, CancellationToken cancellationToken = default);

        Task<PagedResult<ItemResponse>> ListAsync(ListItemsQuery query, CancellationToken cancellationToken = default);

        Task<ItemResponse> UpdateAsync(Guid itemId, UpdateItemRequest request, CancellationToken cancellationToken = default);

        Task SoftDeleteAsync(Guid itemId, CancellationToken cancellationToken = default);
    }
}
