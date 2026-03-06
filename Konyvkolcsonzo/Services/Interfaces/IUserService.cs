using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Models;

namespace Konyvkolcsonzo.Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(LoginDto dto);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);
    }
}