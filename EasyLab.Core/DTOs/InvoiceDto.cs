using System;

namespace EasyLab.Core.DTOs
{
    public class InvoiceDto
    {
        public Guid? Id { get; set; }
        public Guid OrderId { get; set; }
        public decimal SubTotal { get; set; } = 0m;
        public decimal Discount { get; set; } = 0m;
        public decimal Paid { get; set; } = 0m;
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    }
}


