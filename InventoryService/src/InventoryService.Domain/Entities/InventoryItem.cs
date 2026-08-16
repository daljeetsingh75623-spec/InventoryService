using System;

namespace InventoryService.Domain.Entities
{
    /// <summary>
    /// Represents an inventory item tracked by the system.
    /// Maps to the "inventory_items" table.
    /// </summary>
    public class InventoryItem
    {
        public Guid ItemId { get; private set; }
        public string ItemName { get; private set; } = string.Empty;
        public string? Category { get; private set; }
        public int Quantity { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // EF Core requires a parameterless constructor.
        private InventoryItem() { }

        private InventoryItem(Guid itemId, string itemName, string? category, int quantity)
        {
            ItemId = itemId;
            ItemName = itemName;
            Category = category;
            Quantity = quantity;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public static InventoryItem Create(string itemName, string? category, int quantity)
        {
            Validate(itemName, quantity);
            return new InventoryItem(Guid.NewGuid(), itemName.Trim(), category?.Trim(), quantity);
        }

        public void Update(string itemName, string? category, int quantity, bool isActive)
        {
            Validate(itemName, quantity);
            ItemName = itemName.Trim();
            Category = category?.Trim();
            Quantity = quantity;
            IsActive = isActive;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        private static void Validate(string itemName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                throw new ArgumentException("Item name is required.", nameof(itemName));
            }

            if (itemName.Length > 150)
            {
                throw new ArgumentException("Item name cannot exceed 150 characters.", nameof(itemName));
            }

            if (quantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
            }
        }
    }
}
