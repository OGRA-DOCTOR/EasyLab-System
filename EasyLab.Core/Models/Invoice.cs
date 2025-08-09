using System;

namespace EasyLab.Core.Models
{
    /// <summary>
    /// فاتورة مرتبطة بطلب.
    /// </summary>
    public class Invoice
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OrderId { get; set; }

        public decimal SubTotal { get; set; } = 0m;

        public decimal Discount { get; set; } = 0m;

        public decimal Paid { get; set; } = 0m;

        /// <summary>حقل محسوب: ليس مخزنًا في DB افتراضياً (سيتم تجاهله/حسابه عند الحاجة).</summary>
        public decimal Remaining => Math.Max(0, SubTotal - Discount - Paid);

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        public Order? Order { get; set; }
    }
}