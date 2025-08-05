using JWTDemo.Model;
using JWTDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace JWTDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JWTController : ControllerBase
    {
        private static readonly List<User> _users = new();
        private readonly IJwtService _jwt;

        public JWTController(IJwtService jwt)
        {
            _jwt = jwt;

        }

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (_users.Any(u => u.Email == user.Email))
                return BadRequest("User already exists");

            _users.Add(user);
            return Ok("Registration successful");
        }

        [HttpPost("login")]
        public IActionResult Login(UserLoginRequest request)
        {
            var user = _users.FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _jwt.GenerateToken(user);
            return Ok(new { token });
        }
    }
}
