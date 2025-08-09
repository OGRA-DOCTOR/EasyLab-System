using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EasyLab.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Entity)
                   .HasMaxLength(200);

            builder.Property(a => a.Action)
                   .HasMaxLength(100);

            builder.Property(a => a.ChangedBy)
                   .HasMaxLength(200);

            builder.Property(a => a.ChangedAt)
                   .IsRequired();

            builder.Property(a => a.Source)
                   .HasMaxLength(200);

            builder.Property(a => a.Diff)
                   .HasColumnType("nvarchar(max)");

            builder.HasOne(a => a.User)
                   .WithMany(u => u.AuditLogs)
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}