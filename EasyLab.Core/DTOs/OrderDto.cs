using System;
using System.Collections.Generic;

namespace EasyLab.Core.DTOs
{
    public class OrderDto
    {
        public Guid? Id { get; set; }
        public Guid PatientId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalPrice { get; set; } = 0m;
        public string? Status { get; set; }

        public List<OrderLineDto> OrderLines { get; set; } = new();
    }
}


