namespace CaixaInvestimentos.DTOs;

public class SimulacaoPorProdutoDiaResponse
{
    public string Produto { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public int QuantidadeSimulacoes { get; set; }
    public double MediaValorFinal { get; set; }
}