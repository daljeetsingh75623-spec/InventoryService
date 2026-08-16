using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Common;
using InventoryService.Application.DTOs;
using InventoryService.Application.Interfaces;
using InventoryService.Application.Mappings;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Exceptions;

namespace InventoryService.Application.Services
{
    public class InventoryItemService : IInventoryItemService
    {
        private readonly IInventoryItemRepository _repository;

        public InventoryItemService(IInventoryItemRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ValidationAppException("Request body is required.");
            }

            var item = InventoryItem.Create(request.ItemName, request.Category, request.Quantity);

            await _repository.AddAsync(item, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return item.ToResponse();
        }

        public async Task<ItemResponse> GetByIdAsync(Guid itemId, CancellationToken cancellationToken = default)
        {
            var item = await _repository.GetByIdAsync(itemId, cancellationToken)
                ?? throw NotFoundException.ForEntity("InventoryItem", itemId);

            return item.ToResponse();
        }

        public async Task<PagedResult<ItemResponse>> ListAsync(ListItemsQuery query, CancellationToken cancellationToken = default)
        {
            query ??= new ListItemsQuery();

            int? pageNumber = query.PageNumber;
            int? pageSize = query.PageSize;

            if (pageNumber.HasValue || pageSize.HasValue)
            {
                pageNumber = pageNumber is null or < 1 ? PaginationDefaults.DefaultPageNumber : pageNumber;
                pageSize = pageSize is null or < 1 ? PaginationDefaults.DefaultPageSize : Math.Min(pageSize.Value, PaginationDefaults.MaxPageSize);
            }

            var result = await _repository.GetPagedAsync(pageNumber, pageSize, query.Category, query.IsActive, cancellationToken);

            return new PagedResult<ItemResponse>
            {
                Items = result.Items.Select(i => i.ToResponse()).ToList(),
                PageNumber = pageNumber ?? PaginationDefaults.DefaultPageNumber,
                PageSize = pageSize ?? result.TotalCount,
                TotalCount = result.TotalCount
            };
        }

        public async Task<ItemResponse> UpdateAsync(Guid itemId, UpdateItemRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new ValidationAppException("Request body is required.");
            }

            var item = await _repository.GetByIdAsync(itemId, cancellationToken)
                ?? throw NotFoundException.ForEntity("InventoryItem", itemId);

            item.Update(request.ItemName, request.Category, request.Quantity, request.IsActive);

            await _repository.SaveChangesAsync(cancellationToken);

            return item.ToResponse();
        }

        public async Task SoftDeleteAsync(Guid itemId, CancellationToken cancellationToken = default)
        {
            var item = await _repository.GetByIdAsync(itemId, cancellationToken)
                ?? throw NotFoundException.ForEntity("InventoryItem", itemId);

            item.Deactivate();

            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
