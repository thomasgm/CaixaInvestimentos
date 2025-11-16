using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Models;

namespace CaixaInvestimentos.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> Login(LoginRequest request);
    Task<Usuario?> Register(LoginRequest request);
}