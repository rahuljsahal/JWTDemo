using JWTDemo.Model;

namespace JWTDemo.Services
{
    public interface IJwtService
    {
        public string GenerateToken(User user);
    }
}
