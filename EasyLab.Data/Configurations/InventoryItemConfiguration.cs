using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.ToTable("InventoryItems");

            builder.HasKey(ii => ii.Id);

            builder.Property(ii => ii.Name)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(ii => ii.Code)
                   .HasMaxLength(64);

            builder.Property(ii => ii.Quantity)
                   .IsRequired();

            builder.Property(ii => ii.Threshold)
                   .IsRequired();
        }
    }
}