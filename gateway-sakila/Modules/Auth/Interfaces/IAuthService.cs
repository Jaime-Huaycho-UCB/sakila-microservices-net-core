using GatewaySakila.Modules.Auth.Application.DTOs;

namespace GatewaySakila.Modules.Auth.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto> Login(LoginDto dto);
    Task<TokenResponseDto> Register(RegisterDto dto);
}
