using System;
using System.Collections.Generic;

namespace EasyLab.Core.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Username { get; set; } = string.Empty;

        /// <summary>Password hash (تخزين الهاش فقط).</summary>
        public string PasswordHash { get; set; } = string.Empty;

        public string PasswordSalt { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        /// <summary>سجلات التدقيق التي قام بها هذا المستخدم (اختياري).</summary>
        public List<AuditLog>? AuditLogs { get; set; }
    }
}