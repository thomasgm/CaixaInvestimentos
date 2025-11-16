namespace CaixaInvestimentos.DTOs;

public class SimulacaoResponse
{
    public ProdutoValidado ProdutoValidado { get; set; } = new();
    public ResultadoSimulacao ResultadoSimulacao { get; set; } = new();
    public string DataSimulacao { get; set; } = string.Empty;
}

public class ProdutoValidado
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public double Rentabilidade { get; set; }
    public string Risco { get; set; } = string.Empty;
}

public class ResultadoSimulacao
{
    public double ValorFinal { get; set; }
    public double RentabilidadeEfetiva { get; set; }
    public int PrazoMeses { get; set; }
}