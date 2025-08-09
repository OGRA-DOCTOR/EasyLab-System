using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyLab.Client.Desktop.Services
{
    public class LocalDbContext : DbContext
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Test> Tests => Set<Test>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderLine> OrderLines => Set<OrderLine>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
        public DbSet<ReferenceRange> ReferenceRanges => Set<ReferenceRange>();
        public DbSet<User> Users => Set<User>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Use same configurations as server by convention if needed in future.
            base.OnModelCreating(modelBuilder);
        }
    }
}


