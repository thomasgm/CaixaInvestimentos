namespace CaixaInvestimentos.DTOs;

public class PerfilRiscoResponse
{
    public long ClienteId { get; set; }
    public string Perfil { get; set; } = string.Empty;
    public int Pontuacao { get; set; }
    public string Descricao { get; set; } = string.Empty;
}