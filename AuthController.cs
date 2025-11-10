using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookStore.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BookStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("login")]
    public ActionResult<object> Login([FromBody] LoginDto dto)
    {
    if (string.Equals(dto.Username, "Anirudh", StringComparison.OrdinalIgnoreCase) && dto.Password == "123456")
        {
            var key = _config["Jwt:Key"] ?? string.Empty;
            var issuer = _config["Jwt:Issuer"] ?? "BookStore.Api";
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var claims = new[] { new Claim(ClaimTypes.Name, dto.Username), new Claim(ClaimTypes.Role, "Admin") };
            var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer: issuer, claims: claims, expires: DateTime.UtcNow.AddHours(6), signingCredentials: creds);
            var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = tokenStr, expires = token.ValidTo });
        }
        return Unauthorized(new { message = "Invalid credentials" });
    }
}
