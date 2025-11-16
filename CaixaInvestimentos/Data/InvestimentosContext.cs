using CaixaInvestimentos.Models;
using Microsoft.EntityFrameworkCore;

namespace CaixaInvestimentos.Data;

public class InvestimentosContext : DbContext
{
    public InvestimentosContext(DbContextOptions<InvestimentosContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Simulacao> Simulacoes { get; set; }
    public DbSet<Investimento> Investimentos { get; set; }
    public DbSet<Telemetria> Telemetrias { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
}