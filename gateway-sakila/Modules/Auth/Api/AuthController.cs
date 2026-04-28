using GatewaySakila.Modules.Auth.Application.DTOs;
using GatewaySakila.Modules.Auth.Interfaces;
using GatewaySakila.Shared.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace GatewaySakila.Modules.Auth.Api;

[Route("api/auth")]
public class AuthController(IAuthService service) : BaseController
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto) =>
        Ok(await service.Login(dto));

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto) =>
        Ok(await service.Register(dto));
}
