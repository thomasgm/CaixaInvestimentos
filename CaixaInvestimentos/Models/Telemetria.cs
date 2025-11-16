namespace CaixaInvestimentos.Models;

public class Telemetria
{
    public long Id { get; set; }
    public string NomeServico { get; set; } = string.Empty;
    public long TempoRespostaMs { get; set; }
    public DateTime Timestamp { get; set; }
    public bool Sucesso { get; set; }
}