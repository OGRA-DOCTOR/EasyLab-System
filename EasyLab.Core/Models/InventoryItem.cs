using System;

namespace EasyLab.Core.Models
{
    public class InventoryItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string? Code { get; set; }

        public int Quantity { get; set; } = 0;

        public string? Unit { get; set; }

        public int Threshold { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
}