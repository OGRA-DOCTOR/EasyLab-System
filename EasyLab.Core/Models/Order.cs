using System;
using System.Collections.Generic;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// يمثل طلب فحص صادر لمريض.
    /// </summary>
    public class Order
    {
        /// <summary>المعرف الأساسي للطلب.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>المعرف المرتبط بالمريض.</summary>
        public Guid PatientId { get; set; }

        /// <summary>المستخدم الذي أنشأ الطلب (اختياري).</summary>
        public Guid? CreatedByUserId { get; set; }

        /// <summary>تاريخ الطلب.</summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>المبلغ الإجمالي.</summary>
        public decimal TotalPrice { get; set; } = 0m;

        /// <summary>حالة الطلب.</summary>
        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        /// <summary>Navigation إلى المريض.</summary>
        public Patient? Patient { get; set; }

        /// <summary>سطر الطلب.</summary>
        public List<OrderLine>? OrderLines { get; set; }

        /// <summary>الفاتورة المرتبطة (1:1) — يمكن أن تكون null حتى تتم الفوترة.</summary>
        public Invoice? Invoice { get; set; }
    }
}