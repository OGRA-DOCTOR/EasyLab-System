// --- بداية الكود الكامل والمصحح ---

using System;

namespace EasyLab.Core.DTOs
{
    /// <summary>
    /// يمثل كائن نقل البيانات (DTO) الخاص بالمريض.
    /// يستخدم لنقل بيانات المريض من وإلى واجهة برمجة التطبيقات (API) بشكل آمن.
    /// </summary>
    public class PatientDto
    {
        public Guid? Id { get; set; }

        public string? Title { get; set; }

        // تم تصحيح هذه الخاصية بإعطائها قيمة افتراضية لتجنب تحذير CS8618
        public string FirstName { get; set; } = string.Empty;

        // تم تصحيح هذه الخاصية بإعطائها قيمة افتراضية لتجنب تحذير CS8618
        public string LastName { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        public int? AgeValue { get; set; }

        public string? AgeUnit { get; set; }

        public string? Gender { get; set; }

        public string? Referrer { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}

// --- نهاية الكود الكامل والمصحح ---