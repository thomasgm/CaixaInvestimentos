using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Models;

namespace CaixaInvestimentos.Services.Interfaces;

public interface IInvestimentoService
{
    Task<SimulacaoResponse> SimularInvestimento(SimulacaoRequest request);
    Task<List<Simulacao>> ObterSimulacoes();
    Task<List<SimulacaoPorProdutoDiaResponse>> ObterSimulacoesPorProdutoDia(DateTime? dataInicio, DateTime? dataFim);
    Task<List<Produto>> ObterProdutosRecomendados(string perfil);
    Task<List<Investimento>> ObterInvestimentosCliente(long clienteId);

    Task<Investimento> CriarInvestimento(InvestimentoRequest request);
}