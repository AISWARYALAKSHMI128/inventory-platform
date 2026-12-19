using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.Property(m => m.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(m => m.ReferenceType).HasMaxLength(50);
        builder.Property(m => m.Note).HasMaxLength(500);
        builder.Property(m => m.CreatedBy).HasMaxLength(100);

        builder.HasIndex(m => new { m.ProductId, m.CreatedAtUtc });
        builder.HasIndex(m => new { m.LocationId, m.CreatedAtUtc });

        builder.HasOne(m => m.Product)
            .WithMany()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Location)
            .WithMany()
            .HasForeignKey(m => m.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
