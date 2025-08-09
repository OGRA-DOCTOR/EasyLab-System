using System;

namespace EasyLab.Core.DTOs
{
    public class ReferenceRangeDto
    {
        public Guid? Id { get; set; }
        public Guid TestId { get; set; }
        public decimal? Min { get; set; }
        public decimal? Max { get; set; }
        public int? AgeFrom { get; set; }
        public int? AgeTo { get; set; }
        public string? Gender { get; set; }
        public string? Unit { get; set; }
        public string? Note { get; set; }
    }
}


