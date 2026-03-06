using Konyvkolcsonzo.Data;
using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Models;
using Konyvkolcsonzo.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Konyvkolcsonzo.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly PasswordService _passwordService;

        public UserService(AppDbContext context, PasswordService passwordService, IJwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<User?> RegisterAsync(RegisterDto dto)
        {
            bool exists = await _context.Users.AnyAsync(x => x.Username == dto.Username || x.Email == dto.Email);
            if (exists)
            {
                return null;
            }

            string salt = _passwordService.GenerateSalt();
            string hash = _passwordService.ComputeHmacHash256(dto.Password, salt);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hash,
                Salt = salt,
                Role = dto.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == dto.Username);
            if (user == null)
            {
                return null;
            }

            string hash = _passwordService.ComputeHmacHash256(dto.Password, user.Salt);
            if (hash != user.PasswordHash)
            {
                return null;
            }

            return _jwtService.GenerateToken(user);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        }
    }
}