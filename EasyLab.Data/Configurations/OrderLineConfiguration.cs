using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
    {
        public void Configure(EntityTypeBuilder<OrderLine> builder)
        {
            builder.ToTable("OrderLines");

            builder.HasKey(ol => ol.Id);

            builder.Property(ol => ol.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(ol => ol.ResultValue)
                   .HasMaxLength(400);

            builder.Property(ol => ol.ResultUnit)
                   .HasMaxLength(50);

            builder.Property(ol => ol.Status)
                   .HasMaxLength(50);

            builder.HasOne(ol => ol.Order)
                   .WithMany(o => o.OrderLines)
                   .HasForeignKey(ol => ol.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ol => ol.Test)
                   .WithMany()
                   .HasForeignKey(ol => ol.TestId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}