namespace CaixaInvestimentos.DTOs;

public class TelemetriaResponse
{
    public List<ServicoTelemetria> Servicos { get; set; } = new();
    public Periodo Periodo { get; set; } = new();
}

public class ServicoTelemetria
{
    public string Nome { get; set; } = string.Empty;
    public long QuantidadeChamadas { get; set; }
    public double MediaTempoRespostaMs { get; set; }
}

public class Periodo
{
    public string Inicio { get; set; } = string.Empty;
    public string Fim { get; set; } = string.Empty;
}