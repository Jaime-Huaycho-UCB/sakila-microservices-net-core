using System.Text;
using GatewaySakila.Modules.Auth.Application.Services;
using GatewaySakila.Modules.Auth.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace GatewaySakila.Modules.Auth.Infrastructure;

public static class AuthExtension
{
    public static IServiceCollection AddAuthExtension(this IServiceCollection services, IConfiguration config)
    {
        var secret = config["Jwt:Secret"]!;
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
