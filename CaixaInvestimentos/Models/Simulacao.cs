namespace CaixaInvestimentos.Models;

public class Simulacao
{
    public long Id { get; set; }
    public long ClienteId { get; set; }
    public string Produto { get; set; } = string.Empty;
    public double ValorInvestido { get; set; }
    public double ValorFinal { get; set; }
    public int PrazoMeses { get; set; }
    public DateTime DataSimulacao { get; set; }
    public string TipoProduto { get; set; } = string.Empty;
    public double Rentabilidade { get; set; } 
}