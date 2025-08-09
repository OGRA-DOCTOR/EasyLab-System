using System;

namespace EasyLab.Core.DTOs
{
    public class TestDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Unit { get; set; }
        public decimal Price { get; set; } = 0m;
        public string? Category { get; set; }
        public int DurationEstMinutes { get; set; } = 0;
    }
}


