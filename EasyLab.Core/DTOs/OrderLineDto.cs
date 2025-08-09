using System;

namespace EasyLab.Core.DTOs
{
    public class OrderLineDto
    {
        public Guid? Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid TestId { get; set; }
        public decimal Price { get; set; } = 0m;
        public string? ResultValue { get; set; }
        public string? ResultUnit { get; set; }
        public string? Status { get; set; }
    }
}


