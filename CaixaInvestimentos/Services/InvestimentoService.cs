using CaixaInvestimentos.Data;
using CaixaInvestimentos.DTOs;
using CaixaInvestimentos.Models;
using CaixaInvestimentos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CaixaInvestimentos.Services;

public class InvestimentoService : IInvestimentoService
{
    private readonly InvestimentosContext _context;

    public InvestimentoService(InvestimentosContext context)
    {
        _context = context;
    }

    public async Task<SimulacaoResponse> SimularInvestimento(SimulacaoRequest request)
    {
        // Buscar produto válido no banco
        var produto = await _context.Produtos
            .Where(p => p.Tipo.ToUpper() == request.TipoProduto.ToUpper() && p.Ativo)
            .FirstOrDefaultAsync();

        if (produto == null)
            throw new Exception($"Produto {request.TipoProduto} não encontrado ou inativo");

        // Validar dados de entrada
        if (request.Valor <= 0)
            throw new Exception("Valor deve ser maior que zero");

        if (request.PrazoMeses <= 0)
            throw new Exception("Prazo deve ser maior que zero");

        // Calcular simulação
        var valorFinal = CalcularRendimento(request.Valor, produto.Rentabilidade, request.PrazoMeses);
        var rentabilidadeEfetiva = (valorFinal - request.Valor) / request.Valor;

        // Persistir simulação
        var simulacao = new Simulacao
        {
            ClienteId = request.ClienteId,
            Produto = produto.Nome,
            ValorInvestido = request.Valor,
            ValorFinal = valorFinal,
            PrazoMeses = request.PrazoMeses,
            DataSimulacao = DateTime.UtcNow,
            TipoProduto = produto.Tipo,
            Rentabilidade = produto.Rentabilidade 
        };

        _context.Simulacoes.Add(simulacao);
        await _context.SaveChangesAsync();

        // Montar resposta
        return new SimulacaoResponse
        {
            ProdutoValidado = new ProdutoValidado
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Tipo = produto.Tipo,
                Rentabilidade = produto.Rentabilidade,
                Risco = produto.Risco
            },
            ResultadoSimulacao = new ResultadoSimulacao
            {
                ValorFinal = Math.Round(valorFinal, 2),
                RentabilidadeEfetiva = Math.Round(rentabilidadeEfetiva, 4),
                PrazoMeses = request.PrazoMeses
            },
            DataSimulacao = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };
    }

    private double CalcularRendimento(double valor, double rentabilidadeAnual, int prazoMeses)
    {
        // Fórmula de Juros Compostos: M = C * (1 + i)^n
        // M = Montante final
        // C = Capital inicial
        // i = Taxa de juros mensal
        // n = Número de meses

        var taxaMensal = Math.Pow(1 + rentabilidadeAnual, 1.0 / 12) - 1;
        var montante = valor * Math.Pow(1 + taxaMensal, prazoMeses);

        return montante;
    }

    public async Task<List<Simulacao>> ObterSimulacoes()
    {
        return await _context.Simulacoes
            .OrderByDescending(s => s.DataSimulacao)
            .ToListAsync();
    }

    public async Task<List<SimulacaoPorProdutoDiaResponse>> ObterSimulacoesPorProdutoDia(
    DateTime? dataInicio,
    DateTime? dataFim)
    {
        // Definir período padrão (últimos 30 dias se não especificado)
        var inicio = dataInicio ?? DateTime.UtcNow.AddDays(-30);
        var fim = dataFim ?? DateTime.UtcNow;

        // Ajustar para incluir o dia completo
        var inicioData = inicio.Date;
        var fimData = fim.Date.AddDays(1).AddTicks(-1); // Até 23:59:59 do dia final

        // Buscar dados do banco com filtro de data
        var dados = await _context.Simulacoes
            .Where(s => s.DataSimulacao >= inicioData && s.DataSimulacao <= fimData)
            .Select(s => new
            {
                s.Produto,
                Data = s.DataSimulacao.Date,
                s.ValorFinal
            })
            .ToListAsync();

        // Processar em memória
        var resultado = dados
            .GroupBy(s => new { s.Produto, s.Data })
            .Select(g => new SimulacaoPorProdutoDiaResponse
            {
                Produto = g.Key.Produto,
                Data = g.Key.Data.ToString("yyyy-MM-dd"),
                QuantidadeSimulacoes = g.Count(),
                MediaValorFinal = Math.Round(g.Average(x => x.ValorFinal), 2)
            })
            .OrderByDescending(r => r.Data)
            .ToList();

        return resultado;
    }

    public async Task<List<Produto>> ObterProdutosRecomendados(string perfil)
    {
        // Normalizar o perfil (remover espaços, uppercase)
        var perfilNormalizado = perfil?.Trim().ToUpper() ?? "";

        // Validar perfil ANTES de consultar o banco
        var perfisValidos = new[] { "CONSERVADOR", "MODERADO", "AGRESSIVO" };
        if (!perfisValidos.Contains(perfilNormalizado))
        {
            throw new Exception($"Perfil '{perfil}' inválido. Use: Conservador, Moderado ou Agressivo");
        }

        // Buscar produtos ativos
        var query = _context.Produtos.Where(p => p.Ativo);

        // Filtrar por perfil de risco
        query = perfilNormalizado switch
        {
            "CONSERVADOR" => query.Where(p => p.Risco == "Baixo"),
            "MODERADO" => query.Where(p => p.Risco == "Baixo" || p.Risco == "Médio"),
            "AGRESSIVO" => query, // Todos os produtos
            _ => throw new Exception("Erro interno ao filtrar produtos") // Nunca deveria chegar aqui
        };

        return await query.OrderByDescending(p => p.Rentabilidade).ToListAsync();
    }

    public async Task<List<Investimento>> ObterInvestimentosCliente(long clienteId)
    {
        return await _context.Investimentos
            .Where(i => i.ClienteId == clienteId)
            .OrderByDescending(i => i.Data)
            .ToListAsync();
    }

    public async Task<Investimento> CriarInvestimento(InvestimentoRequest request)
    {
        if (request.Valor <= 0)
            throw new Exception("Valor deve ser maior que zero");

        var investimento = new Investimento
        {
            ClienteId = request.ClienteId,
            Tipo = request.Tipo,
            Valor = request.Valor,
            Rentabilidade = request.Rentabilidade,
            Data = DateTime.UtcNow
        };

        _context.Investimentos.Add(investimento);
        await _context.SaveChangesAsync();

        return investimento;
    }
}