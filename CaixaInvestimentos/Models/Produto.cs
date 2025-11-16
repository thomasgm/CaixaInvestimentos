namespace CaixaInvestimentos.Models;

public class Produto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public double Rentabilidade { get; set; }
    public string Risco { get; set; } = string.Empty;
    public double LiquidezDias { get; set; }
    public bool Ativo { get; set; } = true;
}