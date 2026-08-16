using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryService.Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Maps InventoryItem to the "inventory_items" table exactly as defined
    /// in database/init.sql (column names, types, defaults, indexes).
    /// </summary>
    public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.ToTable("inventory_items");

            builder.HasKey(x => x.ItemId);

            builder.Property(x => x.ItemId)
                .HasColumnName("item_id")
                .HasColumnType("uuid")
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.ItemName)
                .HasColumnName("item_name")
                .HasColumnType("varchar(150)")
                .IsRequired();

            builder.Property(x => x.Category)
                .HasColumnName("category")
                .HasColumnType("varchar(100)");

            builder.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            builder.ToTable(t => t.HasCheckConstraint("CK_inventory_items_quantity", "quantity >= 0"));

            builder.Property(x => x.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp");

            builder.HasIndex(x => x.ItemName).HasDatabaseName("idx_inventory_item_name");
            builder.HasIndex(x => x.IsActive).HasDatabaseName("idx_inventory_is_active");
        }
    }
}
