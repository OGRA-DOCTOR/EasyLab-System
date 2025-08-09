using EasyLab.Core.Models;
using EasyLab.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Controllers
{
    public class AssignPermissionRequest
    {
        public string Role { get; set; } = "User";
        public string PermissionName { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class PermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PermissionsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Permissions.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
            return Ok(list);
        }

        [HttpPost("assign")]
        public async Task<IActionResult> Assign([FromBody] AssignPermissionRequest request)
        {
            var perm = await _db.Permissions.FirstOrDefaultAsync(p => p.Name == request.PermissionName);
            if (perm == null) return NotFound("Permission not found");

            var exists = await _db.RolePermissions.AnyAsync(rp => rp.Role == request.Role && rp.PermissionId == perm.Id);
            if (exists) return Conflict("Already assigned");

            _db.RolePermissions.Add(new RolePermission { Role = request.Role, PermissionId = perm.Id });
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke([FromBody] AssignPermissionRequest request)
        {
            var perm = await _db.Permissions.FirstOrDefaultAsync(p => p.Name == request.PermissionName);
            if (perm == null) return NotFound("Permission not found");

            var rp = await _db.RolePermissions.FirstOrDefaultAsync(x => x.Role == request.Role && x.PermissionId == perm.Id);
            if (rp == null) return NotFound("Assignment not found");

            _db.RolePermissions.Remove(rp);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}


