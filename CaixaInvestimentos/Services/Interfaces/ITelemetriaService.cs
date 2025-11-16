using CaixaInvestimentos.DTOs;

namespace CaixaInvestimentos.Services.Interfaces;

public interface ITelemetriaService
{
    Task RegistrarChamada(string nomeServico, long tempoMs, bool sucesso);
    Task<TelemetriaResponse> ObterTelemetria(DateTime inicio, DateTime fim);
}