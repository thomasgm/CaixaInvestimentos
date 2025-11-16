namespace CaixaInvestimentos.Models;

public class Investimento
{
    public long Id { get; set; }
    public long ClienteId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public double Valor { get; set; }
    public double Rentabilidade { get; set; }
    public DateTime Data { get; set; }
}