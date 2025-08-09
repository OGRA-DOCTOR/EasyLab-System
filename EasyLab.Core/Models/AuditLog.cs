using System;

namespace EasyLab.Core.Models
{
    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Entity { get; set; }

        public Guid? EntityId { get; set; }

        public string? Action { get; set; }

        public string? ChangedBy { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public string? Diff { get; set; }

        public string? Source { get; set; }

        /// <summary>خانة اختيارية لربط سجل التدقيق بمستخدم مسجّل.</summary>
        public Guid? UserId { get; set; }

        public User? User { get; set; }
    }
}