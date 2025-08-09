using EasyLab.Core.DTOs.Auth;
using EasyLab.Core.Interfaces;
using EasyLab.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(IUserService users, ApplicationDbContext db, IConfiguration config)
        {
            _users = users;
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var user = await _users.ValidateCredentialsAsync(request.Username, request.Password);
            if (user == null) return Unauthorized();

            var role = user.Role ?? "User";

            // permissions from DB by role
            var permissionNames = await _db.RolePermissions
                .AsNoTracking()
                .Where(rp => rp.Role == role)
                .Include(rp => rp.Permission)
                .Select(rp => rp.Permission!.Name)
                .ToListAsync();

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, role)
            };
            claims.AddRange(permissionNames.Select(p => new Claim("permission", p)));

            var token = GenerateToken(claims);
            return Ok(new { token });
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var exists = await _db.Users.AnyAsync(u => u.Username == request.Username);
            if (exists) return Conflict("Username already exists");
            var user = await _users.RegisterAsync(request);
            return Ok(new { user.Id, user.Username, user.Role });
        }

        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var key = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
            var issuer = _config["Jwt:Issuer"] ?? "easylab";
            var audience = _config["Jwt:Audience"] ?? "easylab.clients";
            var expiresMinutes = int.TryParse(_config["Jwt:ExpiresMinutes"], out var m) ? m : 60;

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}


