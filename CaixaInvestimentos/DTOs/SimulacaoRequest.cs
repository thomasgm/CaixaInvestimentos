namespace CaixaInvestimentos.DTOs;

public class SimulacaoRequest
{
    public long ClienteId { get; set; }
    public double Valor { get; set; }
    public int PrazoMeses { get; set; }
    public string TipoProduto { get; set; } = string.Empty;
}