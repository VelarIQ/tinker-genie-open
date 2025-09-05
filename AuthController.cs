using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TinkerGenie.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { Message = "Username and password are required" });
            }

            var testUsers = new Dictionary<string, string>
            {
                {"Chris", "TinkerGenie2025!"},
                {"Amber", "TinkerGenie2025!"},
                {"Mike", "TinkerGenie2025!"},
                {"John", "TinkerGenie2025!"},
                {"Joleen", "TinkerGenie2025!"},
                {"Leighton", "TinkerGenie2025!"},
                {"Matt", "TinkerGenie2025!"}
            };
            
            if (testUsers.ContainsKey(request.Username) && testUsers[request.Username] == request.Password)
            {
                var token = GenerateJwtToken(request.Username);
                return Ok(new LoginResponse 
                { 
                    Token = token,
                    UserId = request.Username,
                    Username = request.Username,
                    Email = request.Username + "@tinkergenie.com",
                    Message = "Login successful"
                });
            }
            
            return Unauthorized(new { Message = "Invalid credentials" });
        }

        private string GenerateJwtToken(string username)
        {
            var jwtSecret = _configuration["Jwt:Key"] ?? "your-jwt-secret-key-here-make-it-long-and-secure";
            var key = Encoding.ASCII.GetBytes(jwtSecret);
            
            var claims = new[]
            {
                new Claim("userId", username),
                new Claim("firstName", username),
                new Claim("lastName", "User"),
                new Claim("businessName", "Tinker Genie"),
                new Claim("email", username + "@tinkergenie.com")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"] ?? "TinkerGenie",
                Audience = _configuration["Jwt:Audience"] ?? "TinkerGenieUsers"
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginResponse
    {
        public string Token { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Message { get; set; } = "";
    }
}
