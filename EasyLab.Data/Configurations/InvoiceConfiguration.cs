using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.SubTotal)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Discount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Paid)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.InvoiceDate)
                   .IsRequired();

            // Ignore the computed Remaining property (not mapped)
            builder.Ignore(i => i.Remaining);

            builder.HasOne(i => i.Order)
                   .WithOne(o => o.Invoice)
                   .HasForeignKey<Invoice>(i => i.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}