using System;
using System.Collections.Generic;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// يمثل سجل مريض في النظام.
    /// </summary>
    public class Patient
    {
        /// <summary>المعرف الأساسي للمريض.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>اللقب أو الصفة (مثل: أ., د., السيدة).</summary>
        public string? Title { get; set; }

        /// <summary>الاسم الأول.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>الاسم الأخير.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>تاريخ الميلاد إن وُجد.</summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>قيمة العمر عند الإدخال (إن لم يتوفر BirthDate).</summary>
        public int? AgeValue { get; set; }

        /// <summary>وحدة العمر: "Day", "Month", "Year".</summary>
        public string? AgeUnit { get; set; }

        /// <summary>الجنس.</summary>
        public string? Gender { get; set; }

        /// <summary>جهة الإحالة.</summary>
        public string? Referrer { get; set; }

        /// <summary>الهاتف.</summary>
        public string? Phone { get; set; }

        /// <summary>البريد الإلكتروني.</summary>
        public string? Email { get; set; }

        /// <summary>العنوان.</summary>
        public string? Address { get; set; }

        /// <summary>تاريخ الإنشاء.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>تاريخ آخر تعديل.</summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>علم الحذف الناعم.</summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>قائمة الطلبات المرتبطة بالمريض.</summary>
        public List<Order>? Orders { get; set; }
    }
}