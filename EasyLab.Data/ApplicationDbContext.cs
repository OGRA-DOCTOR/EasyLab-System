// --- بداية الكود الكامل والمصحح ---

using EasyLab.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace EasyLab.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<ReferenceRange> ReferenceRanges { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            SeedPermissions(modelBuilder);
        }

        // --- الدالة التي تم تصحيحها ---
        private void SeedPermissions(ModelBuilder modelBuilder)
        {
            var permissions = new List<Permission>();
            var entities = new[] { "Patients", "Tests", "Orders", "OrderLines", "Invoices", "Inventory", "ReferenceRanges", "Users", "Permissions" };
            var actions = new[] { "Create", "Read", "Update", "Delete" };

            // سنقوم بإنشاء Guids ثابتة باستخدام دالة مساعدة
            int counter = 1;
            foreach (var entity in entities)
            {
                foreach (var action in actions)
                {
                    permissions.Add(new Permission
                    {
                        Id = Guid.Parse($"00000000-0000-0000-0000-{counter.ToString("D12")}"),
                        Name = $"{entity}.{action}"
                    });
                    counter++;
                }
            }

            modelBuilder.Entity<Permission>().HasData(permissions);
        }
    }
}

// --- نهاية الكود الكامل والمصحح ---