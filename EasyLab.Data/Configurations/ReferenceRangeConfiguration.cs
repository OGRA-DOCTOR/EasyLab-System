using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class ReferenceRangeConfiguration : IEntityTypeConfiguration<ReferenceRange>
    {
        public void Configure(EntityTypeBuilder<ReferenceRange> builder)
        {
            builder.ToTable("ReferenceRanges");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Min)
                   .HasColumnType("decimal(18,4)");

            builder.Property(r => r.Max)
                   .HasColumnType("decimal(18,4)");

            builder.Property(r => r.Gender)
                   .HasMaxLength(10);

            builder.Property(r => r.Unit)
                   .HasMaxLength(50);

            builder.HasOne(r => r.Test)
                   .WithMany(t => t.ReferenceRanges)
                   .HasForeignKey(r => r.TestId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}