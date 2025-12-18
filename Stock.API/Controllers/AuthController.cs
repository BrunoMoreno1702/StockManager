using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Npgsql;
using BCrypt.Net;

namespace Stock.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    public AuthController(IConfiguration config) => _config = config;

    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var (hash, role) = await GetUserHashAndRoleAsync(request.Username);
        if (hash == null || !BCrypt.Net.BCrypt.Verify(request.Password, hash))
            return Unauthorized();

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, request.Username)
        };

        if (!string.IsNullOrWhiteSpace(role))
        {
            // normalize role se necessário
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return Ok(new
        {
            access_token = new JwtSecurityTokenHandler().WriteToken(token)
        });
    }

    private async Task<(string? Hash, string? Role)> GetUserHashAndRoleAsync(string username)
    {
        const string sql = """SELECT password_str, role_str FROM stock_manager_users WHERE login_str = @username LIMIT 1""";

        await using var conn = new NpgsqlConnection(
            _config.GetConnectionString("DefaultConnection"));

        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("username", username);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return (null, null);

        var hash = reader.IsDBNull(0) ? null : reader.GetString(0);
        var role = reader.FieldCount > 1 && !reader.IsDBNull(1) ? reader.GetString(1) : null;
        return (hash, role);
    }
}
