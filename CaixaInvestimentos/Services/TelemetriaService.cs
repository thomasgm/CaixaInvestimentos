using CaixaInvestimentos.Data;
using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Models;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CaixaInvestimentos.Services;

public class TelemetriaService : ITelemetriaService
{
    private readonly InvestimentosContext _context;

    public TelemetriaService(InvestimentosContext context)
    {
        _context = context;
    }

    public async Task RegistrarChamada(string nomeServico, long tempoMs, bool sucesso)
    {
        var telemetria = new Telemetria
        {
            NomeServico = nomeServico,
            TempoRespostaMs = tempoMs,
            Timestamp = DateTime.UtcNow,
            Sucesso = sucesso
        };

        _context.Telemetrias.Add(telemetria);
        await _context.SaveChangesAsync();
    }

    public async Task<TelemetriaResponse> ObterTelemetria(DateTime inicio, DateTime fim)
    {
        var telemetrias = await _context.Telemetrias
            .Where(t => t.Timestamp >= inicio && t.Timestamp <= fim && t.Sucesso)
            .ToListAsync();

        var servicos = telemetrias
            .GroupBy(t => t.NomeServico)
            .Select(g => new ServicoTelemetria
            {
                Nome = g.Key,
                QuantidadeChamadas = g.Count(),
                MediaTempoRespostaMs = Math.Round(g.Average(t => t.TempoRespostaMs), 2)
            })
            .ToList();

        return new TelemetriaResponse
        {
            Servicos = servicos,
            Periodo = new Periodo
            {
                Inicio = inicio.ToString("yyyy-MM-dd"),
                Fim = fim.ToString("yyyy-MM-dd")
            }
        };
    }
}