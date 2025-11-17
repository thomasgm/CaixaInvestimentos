using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CaixaInvestimentos.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class InvestimentoController : ControllerBase
{
    private readonly IInvestimentoService _investimentoService;
    private readonly IPerfilRiscoService _perfilRiscoService;
    private readonly ITelemetriaService _telemetriaService;

    public InvestimentoController(
        IInvestimentoService investimentoService,
        IPerfilRiscoService perfilRiscoService,
        ITelemetriaService telemetriaService)
    {
        _investimentoService = investimentoService;
        _perfilRiscoService = perfilRiscoService;
        _telemetriaService = telemetriaService;
    }

    /// <summary>
    /// Simula um investimento com base nos parâmetros fornecidos
    /// </summary>
    [HttpPost("simular-investimento")]
    public async Task<IActionResult> SimularInvestimento([FromBody] SimulacaoRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var resultado = await _investimentoService.SimularInvestimento(request);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("simular-investimento", stopwatch.ElapsedMilliseconds, true);

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("simular-investimento", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna todas as simulações realizadas
    /// </summary>
    [HttpGet("simulacoes")]
    public async Task<IActionResult> ObterSimulacoes()
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var simulacoes = await _investimentoService.ObterSimulacoes();
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("obter-simulacoes", stopwatch.ElapsedMilliseconds, true);

            return Ok(simulacoes);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("obter-simulacoes", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna os valores simulados para cada produto em cada dia
    /// </summary>
    /// <param name="dataInicio">Data inicial (opcional, padrão: 30 dias atrás)</param>
    /// <param name="dataFim">Data final (opcional, padrão: hoje)</param>
    [HttpGet("simulacoes/por-produto-dia")]
    public async Task<IActionResult> ObterSimulacoesPorProdutoDia(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var resultado = await _investimentoService.ObterSimulacoesPorProdutoDia(dataInicio, dataFim);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("simulacoes-por-produto-dia", stopwatch.ElapsedMilliseconds, true);

            // Retornar com informação do período consultado
            var response = new
            {
                periodo = new
                {
                    inicio = (dataInicio ?? DateTime.UtcNow.AddDays(-30)).ToString("yyyy-MM-dd"),
                    fim = (dataFim ?? DateTime.UtcNow).ToString("yyyy-MM-dd")
                },
                total = resultado.Count,
                dados = resultado
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("simulacoes-por-produto-dia", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Calcula e retorna o perfil de risco de um cliente
    /// </summary>
    [HttpGet("perfil-risco/{clienteId}")]
    public async Task<IActionResult> ObterPerfilRisco(long clienteId)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var perfil = await _perfilRiscoService.CalcularPerfilRisco(clienteId);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("perfil-risco", stopwatch.ElapsedMilliseconds, true);

            return Ok(perfil);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("perfil-risco", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna produtos recomendados para um perfil específico
    /// </summary>
    /// <param name="perfil">Nome do perfil: Conservador, Moderado ou Agressivo</param>
    [HttpGet("produtos-recomendados/{perfil}")]
    public async Task<IActionResult> ObterProdutosRecomendados(string perfil)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var produtos = await _investimentoService.ObterProdutosRecomendados(perfil);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("produtos-recomendados", stopwatch.ElapsedMilliseconds, true);

            return Ok(new
            {
                perfil = perfil,
                totalProdutos = produtos.Count,
                produtos = produtos
            });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("produtos-recomendados", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna produtos recomendados para um cliente baseado no seu perfil
    /// </summary>
    /// <param name="clienteId">ID do cliente</param>
    [HttpGet("produtos-recomendados/cliente/{clienteId}")]
    public async Task<IActionResult> ObterProdutosRecomendadosParaCliente(long clienteId)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            // 1. Calcular perfil do cliente
            var perfilRisco = await _perfilRiscoService.CalcularPerfilRisco(clienteId);

            // 2. Buscar produtos para esse perfil
            var produtos = await _investimentoService.ObterProdutosRecomendados(perfilRisco.Perfil);

            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("produtos-recomendados-cliente", stopwatch.ElapsedMilliseconds, true);

            // 3. Retornar produtos + informações do perfil
            return Ok(new
            {
                cliente = new
                {
                    id = clienteId,
                    perfil = perfilRisco.Perfil,
                    pontuacao = perfilRisco.Pontuacao,
                    descricao = perfilRisco.Descricao
                },
                totalProdutos = produtos.Count,
                produtosRecomendados = produtos
            });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("produtos-recomendados-cliente", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna o histórico de investimentos de um cliente
    /// </summary>
    [HttpGet("investimentos/{clienteId}")]
    public async Task<IActionResult> ObterInvestimentosCliente(long clienteId)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var investimentos = await _investimentoService.ObterInvestimentosCliente(clienteId);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("investimentos-cliente", stopwatch.ElapsedMilliseconds, true);

            return Ok(investimentos);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("investimentos-cliente", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retorna dados de telemetria com volumes e tempos de resposta
    /// </summary>
    [HttpGet("telemetria")]
    public async Task<IActionResult> ObterTelemetria(
        [FromQuery] DateTime? inicio,
        [FromQuery] DateTime? fim)
    {
        try
        {
            var dataInicio = inicio ?? DateTime.UtcNow.AddMonths(-1);
            var dataFim = fim ?? DateTime.UtcNow;

            var telemetria = await _telemetriaService.ObterTelemetria(dataInicio, dataFim);

            return Ok(telemetria);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Registra um novo investimento real para o cliente
    /// </summary>
    [HttpPost("investimentos")]
    public async Task<IActionResult> CriarInvestimento([FromBody] InvestimentoRequest request)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var investimento = await _investimentoService.CriarInvestimento(request);
            stopwatch.Stop();

            await _telemetriaService.RegistrarChamada("criar-investimento", stopwatch.ElapsedMilliseconds, true);

            return Ok(investimento);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            await _telemetriaService.RegistrarChamada("criar-investimento", stopwatch.ElapsedMilliseconds, false);

            return BadRequest(new { message = ex.Message });
        }
    }
}