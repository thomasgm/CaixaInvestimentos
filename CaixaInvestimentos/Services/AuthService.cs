using CaixaInvestimentos.Data;
using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Models;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CaixaInvestimentos.Services;

public class AuthService : IAuthService
{
    private readonly InvestimentosContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(InvestimentosContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.Password))
            return null;

        var token = GerarToken(usuario);

        return new LoginResponse
        {
            Token = token,
            Username = usuario.Username
        };
    }

    public async Task<Usuario?> Register(LoginRequest request)
    {
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.Username == request.Username);

        if (usuarioExiste)
            return null;

        var usuario = new Usuario
        {
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "USER"
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return usuario;
    }

    private string GerarToken(Usuario usuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(
            _configuration["Jwt:Key"] ?? "ChaveSecretaSuperSegura12345678901234567890");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim(ClaimTypes.Role, usuario.Role),
                new Claim("id", usuario.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}