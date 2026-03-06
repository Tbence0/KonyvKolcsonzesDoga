using Konyvkolcsonzo.Models;

namespace Konyvkolcsonzo.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}