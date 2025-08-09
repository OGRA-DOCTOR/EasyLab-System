using System;
using System.Collections.Generic;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// يمثل تعريفا لتحليل/فحص.
    /// </summary>
    public class Test
    {
        /// <summary>المعرف الأساسي للتحليل.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>رمز التحليل (اختصار فريد).</summary>
        public string? Code { get; set; }

        /// <summary>اسم التحليل.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>وحدة القياس.</summary>
        public string? Unit { get; set; }

        /// <summary>السعر الافتراضي.</summary>
        public decimal Price { get; set; } = 0m;

        /// <summary>فئة التحليل.</summary>
        public string? Category { get; set; }

        /// <summary>المدة التقديرية بالدقائق.</summary>
        public int DurationEstMinutes { get; set; } = 0;

        /// <summary>التواريخ العامة.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        /// <summary>قائمة نطاقات الإحالة.</summary>
        public List<ReferenceRange>? ReferenceRanges { get; set; }
    }
}