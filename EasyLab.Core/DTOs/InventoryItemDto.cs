using System;

namespace EasyLab.Core.DTOs
{
    public class InventoryItemDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public int Quantity { get; set; } = 0;
        public string? Unit { get; set; }
        public int Threshold { get; set; } = 0;
    }
}


