using System;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// نطاق مرجعي لقيمة تحليل وفق العمر/الجنس.
    /// </summary>
    public class ReferenceRange
    {
        /// <summary>المعرف الأساسي للنطاق.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>المعرف المرتبط بالتحليل.</summary>
        public Guid TestId { get; set; }

        /// <summary>أدنى قيمة.</summary>
        public decimal? Min { get; set; }

        /// <summary>أعلى قيمة.</summary>
        public decimal? Max { get; set; }

        /// <summary>العمر الأدنى (بالسنوات).</summary>
        public int? AgeFrom { get; set; }

        /// <summary>العمر الأقصى (بالسنوات).</summary>
        public int? AgeTo { get; set; }

        /// <summary>الجنس (M/F) أو null.</summary>
        public string? Gender { get; set; }

        /// <summary>وحدة القياس (اختياري).</summary>
        public string? Unit { get; set; }

        /// <summary>ملاحظة.</summary>
        public string? Note { get; set; }

        /// <summary>التاريخ.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>آخر تعديل.</summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>التحليل المرتبط (Navigation).</summary>
        public Test? Test { get; set; }
    }
}