using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using GatewaySakila.Modules.Auth.Application.DTOs;
using GatewaySakila.Modules.Auth.Interfaces;
using GatewaySakila.Shared.Domain.Exceptions;
using Microsoft.IdentityModel.Tokens;

namespace GatewaySakila.Modules.Auth.Application.Services;

public class AuthService(HttpClient http, IConfiguration config) : IAuthService
{
    private readonly string _graphqlUrl = config["Microservices:BusinessGraphqlUrl"]!;
    private readonly string _jwtSecret = config["Jwt:Secret"]!;
    private readonly int _jwtExpiresHours = int.Parse(config["Jwt:ExpiresInHours"]!);

    private async Task<JsonElement?> SendGraphQL(string query, object? variables = null)
    {
        var body = new { query, variables };
        var response = await http.PostAsJsonAsync(_graphqlUrl, body);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        if (json.TryGetProperty("errors", out var errors))
            throw new HttpException(400, new { message = errors[0].GetProperty("message").GetString() });
        return json.GetProperty("data");
    }

    private string GenerateToken(int id, string email, string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: [
                new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim("username", username)
            ],
            expires: DateTime.UtcNow.AddHours(_jwtExpiresHours),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<TokenResponseDto> Login(LoginDto dto)
    {
        var data = await SendGraphQL(
            "query($email: String!) { staffByEmail(email: $email) { id email username password } }",
            new { email = dto.Email });

        if (data == null || data.Value.GetProperty("staffByEmail").ValueKind == JsonValueKind.Null)
            throw new HttpException(401, new { message = "Credenciales incorrectas" });

        var staff = data.Value.GetProperty("staffByEmail");
        var hash = staff.GetProperty("password").GetString() ?? "";
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, hash))
            throw new HttpException(401, new { message = "Credenciales incorrectas" });

        var token = GenerateToken(
            staff.GetProperty("id").GetInt32(),
            staff.GetProperty("email").GetString()!,
            staff.GetProperty("username").GetString()!);
        return new TokenResponseDto { AccessToken = token };
    }

    public async Task<TokenResponseDto> Register(RegisterDto dto)
    {
        var check = await SendGraphQL(
            "query($email: String!) { staffByEmail(email: $email) { id } }",
            new { email = dto.Email });
        if (check != null && check.Value.GetProperty("staffByEmail").ValueKind != JsonValueKind.Null)
            throw new HttpException(409, new { message = "El email ya está registrado" });

        var hashed = BCrypt.Net.BCrypt.HashPassword(dto.Password, 10);
        var data = await SendGraphQL(
            @"mutation($data: CreateStaffInput!) { createStaff(input: $data) { id email username } }",
            new
            {
                data = new
                {
                    firstName = dto.FirstName, lastName = dto.LastName, addressId = dto.AddressId,
                    email = dto.Email, storeId = dto.StoreId, username = dto.Username,
                    password = hashed, active = true
                }
            });

        var staff = data!.Value.GetProperty("createStaff");
        var token = GenerateToken(
            staff.GetProperty("id").GetInt32(),
            staff.GetProperty("email").GetString()!,
            staff.GetProperty("username").GetString()!);
        return new TokenResponseDto { AccessToken = token };
    }
}
