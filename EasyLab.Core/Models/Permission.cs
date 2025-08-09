using System;

namespace EasyLab.Core.Models
{
    public class Permission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty; // e.g., Patients.Read
        public string? Description { get; set; }
    }
}


