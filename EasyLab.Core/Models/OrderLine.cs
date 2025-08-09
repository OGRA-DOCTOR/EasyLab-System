using System;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// سطر في الطلب يمثل تحليلاً واحدًا.
    /// </summary>
    public class OrderLine
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrderId { get; set; }

        public Guid TestId { get; set; }

        /// <summary>السعر لهذا السطر.</summary>
        public decimal Price { get; set; } = 0m;

        /// <summary>قيمة النتيجة (نص) إن أُدخلت.</summary>
        public string? ResultValue { get; set; }

        /// <summary>وحدة النتيجة.</summary>
        public string? ResultUnit { get; set; }

        /// <summary>الحالة: Pending, Collected, Completed, Finalized.</summary>
        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        public Order? Order { get; set; }
        public Test? Test { get; set; }
    }
}