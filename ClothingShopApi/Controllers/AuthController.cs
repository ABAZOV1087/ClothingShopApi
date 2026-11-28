using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ClothingShopApi.Data;
using ClothingShopApi.DTO;
using ClothingShopApi.Models;

namespace ClothingShopApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ShopDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ShopDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Login == dto.Login))
            return BadRequest(new { message = "Пользователь с таким логином уже существует" });

        var user = new User
        {
            Login = dto.Login,
            PasswordHash = ComputeSha256Hash(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            DeliveryAddress = dto.DeliveryAddress,
            Role = UserRole.User
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Регистрация прошла успешно", userId = user.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        string hash = ComputeSha256Hash(dto.Password);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == dto.Login && u.PasswordHash == hash);

        if (user == null)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        string token = GenerateJwtToken(user);
        return Ok(new AuthResponseDto(token, user.Login, user.Role.ToString()));
    }

    private static string ComputeSha256Hash(string rawData)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes);
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "VerySecretSecurityKey1234567890123456"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "ShopApi",
            audience: _configuration["Jwt:Audience"] ?? "ShopApiClients",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}