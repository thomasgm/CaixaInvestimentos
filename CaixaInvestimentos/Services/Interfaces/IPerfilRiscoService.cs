using CaixaInvestimentos.DTOs;

namespace CaixaInvestimentos.Services.Interfaces;

public interface IPerfilRiscoService
{
    Task<PerfilRiscoResponse> CalcularPerfilRisco(long clienteId);
}