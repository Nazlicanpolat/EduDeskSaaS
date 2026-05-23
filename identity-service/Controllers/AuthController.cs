using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduDesk.IdentityService.Controllers;

[ApiController]
[Route("api/identity")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (dto.Email == "admin@edudesk.com" && dto.Password == "Admin123!")
        {
            var token = GenerateJwtToken(dto.Email, "Admin", "tenant-123");
            return Ok(new { Token = token, ExpiresIn = "15 Minutes" });
        }

        if (dto.Email == "student@edudesk.com" && dto.Password == "Student123!")
        {
            var token = GenerateJwtToken(dto.Email, "Student", "tenant-123");
            return Ok(new { Token = token, ExpiresIn = "15 Minutes" });
        }

        return Unauthorized("Hata: E-posta veya sifre hatali!");
    }

    private string GenerateJwtToken(string email, string role, string tenantId)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("EduDeskSuperSecretKeyForJWTAuth2026!");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Role, role),
                new Claim("TenantId", tenantId)
            }),
            Expires = DateTime.UtcNow.AddMinutes(15),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public record LoginDto(string Email, string Password);