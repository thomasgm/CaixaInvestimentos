using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CaixaInvestimentos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Realiza login e retorna token JWT
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.Login(request);

        if (response == null)
            return Unauthorized(new { message = "Usuário ou senha inválidos" });

        return Ok(response);
    }

    /// <summary>
    /// Registra novo usuário
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginRequest request)
    {
        var usuario = await _authService.Register(request);

        if (usuario == null)
            return BadRequest(new { message = "Usuário já existe" });

        return Ok(new { message = "Usuário criado com sucesso", username = usuario.Username });
    }
}