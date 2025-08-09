using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.FirstName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(p => p.LastName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(p => p.Title)
                   .HasMaxLength(50);

            builder.Property(p => p.Phone)
                   .HasMaxLength(50);

            builder.Property(p => p.Email)
                   .HasMaxLength(200);

            builder.Property(p => p.Gender)
                   .HasMaxLength(20);

            builder.Property(p => p.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasMany(p => p.Orders)
                   .WithOne(o => o.Patient)
                   .HasForeignKey(o => o.PatientId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}