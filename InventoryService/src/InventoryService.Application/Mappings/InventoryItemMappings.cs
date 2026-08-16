using InventoryService.Application.DTOs;
using InventoryService.Domain.Entities;

namespace InventoryService.Application.Mappings
{
    public static class InventoryItemMappings
    {
        public static ItemResponse ToResponse(this InventoryItem item) => new ItemResponse
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            Category = item.Category,
            Quantity = item.Quantity,
            IsActive = item.IsActive,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}
