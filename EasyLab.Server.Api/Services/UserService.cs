using EasyLab.Core.DTOs.Auth;
using EasyLab.Core.Interfaces;
using EasyLab.Core.Models;
using EasyLab.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _db;

        public UserService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<User> RegisterAsync(RegisterRequestDto request)
        {
            var salt = Guid.NewGuid().ToString("N");
            var hash = HashPassword(request.Password, salt);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                PasswordSalt = salt,
                PasswordHash = hash,
                Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role,
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username && !u.IsDeleted);
            if (user == null) return null;
            var ok = VerifyPassword(password, user.PasswordSalt, user.PasswordHash);
            return ok ? user : null;
        }

        public string HashPassword(string password, string salt)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password + ":" + salt);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public bool VerifyPassword(string password, string salt, string hash)
        {
            var computed = HashPassword(password, salt);
            return computed == hash;
        }
    }
}


