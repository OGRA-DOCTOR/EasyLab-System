using System;

namespace EasyLab.Core.Models
{
    public class RolePermission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Role { get; set; } = "User"; // Admin or User
        public Guid PermissionId { get; set; }
        public Permission? Permission { get; set; }
    }
}


