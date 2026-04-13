using FinanceiroApi.Auth;
using FinanceiroApi.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinanceiroApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;

    // Usuário fixo (hardcoded) conforme especificação
    private const string AdminUsername = "admin";
    private const string AdminPassword = "admin123";
    private const string UserUsername = "user";
    private const string UserPassword = "user123";

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    /// <summary>POST /auth/login</summary>
    [HttpPost("login")]
    public ActionResult<LoginResponseDto> Login([FromBody] LoginRequestDto dto)
    {
        if (dto.Username == AdminUsername && dto.Password == AdminPassword)
        {
            var token = _jwtService.GerarToken(dto.Username, "Admin");
            return Ok(new LoginResponseDto(token));
        }

        if (dto.Username == UserUsername && dto.Password == UserPassword)
        {
            var token = _jwtService.GerarToken(dto.Username, "User");
            return Ok(new LoginResponseDto(token));
        }

        return Unauthorized(new { message = "Credenciais inválidas." });
    }
}
