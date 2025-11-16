namespace CaixaInvestimentos.DTOs;

public class InvestimentoRequest
{
    public long ClienteId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public double Valor { get; set; }
    public double Rentabilidade { get; set; }
}