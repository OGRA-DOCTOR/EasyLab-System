using EasyLab.Core.DTOs.Auth;
using EasyLab.Core.Models;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync(RegisterRequestDto request);
        Task<User?> ValidateCredentialsAsync(string username, string password);
        string HashPassword(string password, string salt);
        bool VerifyPassword(string password, string salt, string hash);
    }
}


