using CaixaInvestimentos.Models;

namespace CaixaInvestimentos.Data;

public static class DatabaseSeeder
{
    public static void Seed(InvestimentosContext context)
    {
        // Seed Produtos
        if (!context.Produtos.Any())
        {
            context.Produtos.AddRange(
                new Produto
                {
                    Nome = "CDB Caixa 2026",
                    Tipo = "CDB",
                    Rentabilidade = 0.12,
                    Risco = "Baixo",
                    LiquidezDias = 90,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "LCI Caixa Habitacional",
                    Tipo = "LCI",
                    Rentabilidade = 0.10,
                    Risco = "Baixo",
                    LiquidezDias = 180,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "LCA Caixa Agro",
                    Tipo = "LCA",
                    Rentabilidade = 0.105,
                    Risco = "Baixo",
                    LiquidezDias = 180,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Tesouro Selic 2027",
                    Tipo = "TESOURO_DIRETO",
                    Rentabilidade = 0.11,
                    Risco = "Baixo",
                    LiquidezDias = 1,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Tesouro IPCA+ 2035",
                    Tipo = "TESOURO_DIRETO",
                    Rentabilidade = 0.14,
                    Risco = "Médio",
                    LiquidezDias = 1,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Fundo Multimercado Caixa",
                    Tipo = "FUNDO",
                    Rentabilidade = 0.18,
                    Risco = "Alto",
                    LiquidezDias = 30,
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Fundo de Renda Fixa",
                    Tipo = "FUNDO",
                    Rentabilidade = 0.13,
                    Risco = "Médio",
                    LiquidezDias = 7,
                    Ativo = true
                }
            );
        }

        // Seed Usuário Admin
        if (!context.Usuarios.Any())
        {
            context.Usuarios.Add(new Usuario
            {
                Username = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "ADMIN"
            });
        }

        // Seed Investimentos de Exemplo (Cliente 123)
        if (!context.Investimentos.Any())
        {
            context.Investimentos.AddRange(
                new Investimento
                {
                    ClienteId = 123,
                    Tipo = "CDB",
                    Valor = 5000,
                    Rentabilidade = 0.12,
                    Data = DateTime.UtcNow.AddMonths(-6)
                },
                new Investimento
                {
                    ClienteId = 123,
                    Tipo = "FUNDO",
                    Valor = 3000,
                    Rentabilidade = 0.18,
                    Data = DateTime.UtcNow.AddMonths(-3)
                },
                new Investimento
                {
                    ClienteId = 123,
                    Tipo = "TESOURO_DIRETO",
                    Valor = 10000,
                    Rentabilidade = 0.11,
                    Data = DateTime.UtcNow.AddMonths(-1)
                }
            );
        }

        context.SaveChanges();
    }
}