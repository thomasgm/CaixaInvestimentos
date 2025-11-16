using CaixaInvestimentos.Data;
using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CaixaInvestimentos.Services;

public class PerfilRiscoService : IPerfilRiscoService
{
    private readonly InvestimentosContext _context;

    public PerfilRiscoService(InvestimentosContext context)
    {
        _context = context;
    }

    public async Task<PerfilRiscoResponse> CalcularPerfilRisco(long clienteId)
    {
        // Buscar histórico de investimentos do cliente
        var investimentos = await _context.Investimentos
            .Where(i => i.ClienteId == clienteId)
            .ToListAsync();

        var simulacoes = await _context.Simulacoes
            .Where(s => s.ClienteId == clienteId)
            .ToListAsync();

        // Calcular pontuação baseada em 3 critérios:
        int pontuacao = 0;

        // 1. Volume de investimentos + simulações (0-40 pontos)
        var volumeInvestimentos = investimentos.Sum(i => i.Valor);
        var volumeSimulacoes = simulacoes.Sum(s => s.ValorInvestido);
        var volumeTotal = volumeInvestimentos + volumeSimulacoes;

        if (volumeTotal > 100000)
            pontuacao += 40;
        else if (volumeTotal > 50000)
            pontuacao += 30;
        else if (volumeTotal > 10000)
            pontuacao += 20;
        else
            pontuacao += 10;

        // 2. Frequência de movimentações (0-30 pontos)
        var frequencia = investimentos.Count + simulacoes.Count;
        if (frequencia > 20)
            pontuacao += 30;
        else if (frequencia > 10)
            pontuacao += 20;
        else if (frequencia > 5)
            pontuacao += 10;

        // 3. Preferência por rentabilidade (0-30 pontos)
        // Agora usa rentabilidade salva nas simulações!
        var rentabilidades = new List<double>();

        // Adicionar rentabilidade dos investimentos
        rentabilidades.AddRange(investimentos.Select(i => i.Rentabilidade));

        // Adicionar rentabilidade das simulações
        rentabilidades.AddRange(simulacoes.Select(s => s.Rentabilidade));

        var mediaRentabilidade = rentabilidades.Any() ?
            rentabilidades.Average() : 0.05;

        if (mediaRentabilidade > 0.15)
            pontuacao += 30;
        else if (mediaRentabilidade > 0.10)
            pontuacao += 20;
        else
            pontuacao += 10;

        // Determinar perfil baseado na pontuação
        string perfil;
        string descricao;

        if (pontuacao >= 70)
        {
            perfil = "Agressivo";
            descricao = "Busca alta rentabilidade e aceita maiores riscos.";
        }
        else if (pontuacao >= 40)
        {
            perfil = "Moderado";
            descricao = "Perfil equilibrado entre segurança e rentabilidade.";
        }
        else
        {
            perfil = "Conservador";
            descricao = "Prioriza segurança e liquidez dos investimentos.";
        }

        return new PerfilRiscoResponse
        {
            ClienteId = clienteId,
            Perfil = perfil,
            Pontuacao = pontuacao,
            Descricao = descricao
        };
    }
}