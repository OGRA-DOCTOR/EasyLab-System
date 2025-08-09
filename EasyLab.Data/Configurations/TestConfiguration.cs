using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class TestConfiguration : IEntityTypeConfiguration<Test>
    {
        public void Configure(EntityTypeBuilder<Test> builder)
        {
            builder.ToTable("Tests");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Code)
                   .HasMaxLength(64);

            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(t => t.Unit)
                   .HasMaxLength(50);

            builder.Property(t => t.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(t => t.Category)
                   .HasMaxLength(100);

            builder.Property(t => t.IsDeleted)
                   .HasDefaultValue(false);
        }
    }
}