# 🏦 API de Investimentos CAIXA

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite)](https://www.sqlite.org/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)](https://www.docker.com/)
[![Swagger](https://img.shields.io/badge/Swagger-Enabled-85EA2D?logo=swagger)](https://swagger.io/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> API REST completa para simulação e gestão de investimentos com análise automática de perfil de risco dinâmico. Desenvolvida em C# .NET 8 com Entity Framework Core e SQLite.

---

## 📋 Índice

- [Sobre o Projeto](#-sobre-o-projeto)
- [Funcionalidades](#-funcionalidades)
- [Tecnologias](#-tecnologias)
- [Pré-requisitos](#-pré-requisitos)
- [Instalação](#-instalação)
- [Como Usar](#-como-usar)
- [Endpoints da API](#-endpoints-da-api)
- [Motor de Recomendação](#-motor-de-recomendação)
- [Exemplos de Uso](#-exemplos-de-uso)
- [Testes](#-testes)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Banco de Dados](#-banco-de-dados)
- [Deploy com Docker](#-deploy-com-docker)
- [Contribuindo](#-contribuindo)
- [Licença](#-licença)

---

## 🎯 Sobre o Projeto

A **API de Investimentos CAIXA** é uma solução completa para simulação de investimentos financeiros que analisa automaticamente o comportamento do cliente e ajusta seu perfil de risco de forma dinâmica.

### Problema que Resolve

- ✅ Simula retornos de diferentes tipos de investimentos
- ✅ Analisa perfil de risco do cliente automaticamente
- ✅ Recomenda produtos adequados ao perfil
- ✅ Monitora histórico de investimentos e simulações
- ✅ Fornece telemetria para análise de performance

### Desafio CAIXA

Este projeto foi desenvolvido como resposta ao desafio técnico da CAIXA para criação de uma plataforma digital de investimentos acessível a todos os brasileiros.

---

## ✨ Funcionalidades

### 🔐 Autenticação
- [x] Registro de usuários com senha hasheada (BCrypt)
- [x] Login com geração de token JWT
- [x] Autenticação em todos os endpoints protegidos
- [x] Expiração de token configurável (8 horas)

### 💰 Simulações de Investimento
- [x] Cálculo de rendimento com juros compostos
- [x] Suporte a CDB, LCI, LCA, Tesouro Direto e Fundos
- [x] Validação de dados de entrada
- [x] Persistência automática de simulações
- [x] Histórico completo de simulações

### 📊 Análise de Perfil de Risco
- [x] Algoritmo de pontuação baseado em 3 critérios
- [x] Classificação em Conservador, Moderado ou Agressivo
- [x] Atualização automática baseada em comportamento
- [x] Considera investimentos reais e simulações

### 🎯 Recomendações Inteligentes
- [x] Produtos filtrados por perfil de risco
- [x] Recomendações personalizadas por cliente
- [x] Ordenação por rentabilidade

### 📈 Relatórios e Análises
- [x] Agregação de simulações por produto e dia
- [x] Filtros por período customizável
- [x] Histórico de investimentos
- [x] Telemetria de performance da API

---

## 🚀 Tecnologias

### Backend
- **[.NET 8](https://dotnet.microsoft.com/)** - Framework principal
- **[ASP.NET Core](https://docs.microsoft.com/aspnet/core)** - Web API
- **[Entity Framework Core 8](https://docs.microsoft.com/ef/core/)** - ORM

### Banco de Dados
- **[SQLite](https://www.sqlite.org/)** - Banco de dados leve e portátil

### Segurança
- **[JWT Bearer](https://jwt.io/)** - Autenticação e autorização
- **[BCrypt.NET](https://github.com/BcryptNet/bcrypt.net)** - Hash de senhas

### Documentação
- **[Swagger/OpenAPI](https://swagger.io/)** - Documentação interativa da API

### DevOps
- **[Docker](https://www.docker.com/)** - Containerização
- **[Docker Compose](https://docs.docker.com/compose/)** - Orquestração

---

## 📋 Pré-requisitos

Escolha uma das opções:

### Opção 1: Com Docker (Recomendado)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) instalado

### Opção 2: Sem Docker
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)

---

## 🔧 Instalação

### Opção 1: Com Docker

```bash
# 1. Clone o repositório
git clone https://github.com/seu-usuario/caixa-investimentos.git
cd caixa-investimentos

# 2. Build e execute
docker-compose up --build

# 3. Acesse a API
# Swagger: http://localhost:5000
# API: http://localhost:5000/api
```

### Opção 2: Sem Docker

```bash
# 1. Clone o repositório
git clone https://github.com/seu-usuario/caixa-investimentos.git
cd caixa-investimentos

# 2. Restaure as dependências
dotnet restore

# 3. Execute o projeto
dotnet run

# 4. Acesse a API
# Swagger: http://localhost:5000
# API: http://localhost:5000/api
```

### Opção 3: Visual Studio 2022

1. Abra o arquivo `CaixaInvestimentos.sln`
2. Pressione `F5` para executar
3. O navegador abrirá automaticamente no Swagger

---

## 📖 Como Usar

### 1️⃣ Registrar um Usuário

**Endpoint:** `POST /api/auth/register`

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "maria",
    "password": "senha123"
  }'
```

**Resposta:**
```json
{
  "message": "Usuário criado com sucesso",
  "username": "maria"
}
```

### 2️⃣ Fazer Login

**Endpoint:** `POST /api/auth/login`

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "maria",
    "password": "senha123"
  }'
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "maria"
}
```

**⚠️ IMPORTANTE:** Copie o `token` para usar nos próximos endpoints!

### 3️⃣ Simular um Investimento

**Endpoint:** `POST /api/simular-investimento`

```bash
curl -X POST http://localhost:5000/api/simular-investimento \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer SEU_TOKEN_AQUI" \
  -d '{
    "clienteId": 123,
    "valor": 10000,
    "prazoMeses": 12,
    "tipoProduto": "CDB"
  }'
```

**Resposta:**
```json
{
  "produtoValidado": {
    "id": 1,
    "nome": "CDB Caixa 2026",
    "tipo": "CDB",
    "rentabilidade": 0.12,
    "risco": "Baixo"
  },
  "resultadoSimulacao": {
    "valorFinal": 11200.00,
    "rentabilidadeEfetiva": 0.12,
    "prazoMeses": 12
  },
  "dataSimulacao": "2025-11-16T10:30:00Z"
}
```

### 4️⃣ Consultar Perfil de Risco

**Endpoint:** `GET /api/perfil-risco/{clienteId}`

```bash
curl -X GET http://localhost:5000/api/perfil-risco/123 \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

**Resposta:**
```json
{
  "clienteId": 123,
  "perfil": "Moderado",
  "pontuacao": 65,
  "descricao": "Perfil equilibrado entre segurança e rentabilidade."
}
```

### 5️⃣ Obter Produtos Recomendados

**Endpoint:** `GET /api/produtos-recomendados/cliente/{clienteId}`

```bash
curl -X GET http://localhost:5000/api/produtos-recomendados/cliente/123 \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

**Resposta:**
```json
{
  "cliente": {
    "id": 123,
    "perfil": "Moderado",
    "pontuacao": 65,
    "descricao": "Perfil equilibrado entre segurança e rentabilidade."
  },
  "produtosRecomendados": [
    {
      "id": 1,
      "nome": "CDB Caixa 2026",
      "tipo": "CDB",
      "rentabilidade": 0.12,
      "risco": "Baixo"
    },
    {
      "id": 5,
      "nome": "Tesouro IPCA+ 2035",
      "tipo": "TESOURO_DIRETO",
      "rentabilidade": 0.14,
      "risco": "Médio"
    }
  ]
}
```

---

## 🌐 Endpoints da API

### 🔐 Autenticação

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| POST | `/api/auth/register` | Registrar novo usuário | ❌ |
| POST | `/api/auth/login` | Fazer login | ❌ |

### 💰 Simulações

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| POST | `/api/simular-investimento` | Simular investimento | ✅ |
| GET | `/api/simulacoes` | Listar todas simulações | ✅ |
| GET | `/api/simulacoes/por-produto-dia` | Agregação por produto/dia | ✅ |

### 📊 Perfil e Recomendações

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| GET | `/api/perfil-risco/{clienteId}` | Calcular perfil de risco | ✅ |
| GET | `/api/produtos-recomendados/{perfil}` | Produtos por perfil | ✅ |
| GET | `/api/produtos-recomendados/cliente/{clienteId}` | Produtos recomendados para cliente | ✅ |

### 💼 Investimentos

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| POST | `/api/investimentos` | Criar investimento real | ✅ |
| GET | `/api/investimentos/{clienteId}` | Histórico de investimentos | ✅ |

### 📈 Telemetria

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| GET | `/api/telemetria` | Métricas de performance | ✅ |

---

## 🤖 Motor de Recomendação

O algoritmo analisa **3 dimensões** do comportamento financeiro:

### 1️⃣ Volume de Investimentos (0-30 pontos)

```
> R$ 100.000 = 30 pontos
> R$ 50.000  = 20 pontos
> R$ 10.000  = 10 pontos
< R$ 10.000  = 5 pontos
```

### 2️⃣ Frequência de Movimentações (0-20 pontos)

```
> 20 operações = 20 pontos
> 10 operações = 15 pontos
> 5 operações  = 10 pontos
< 5 operações  = 5 pontos
```

### 3️⃣ Preferência por Rentabilidade (0-50 pontos)

```
> 15% = 50 pontos
> 12% = 35 pontos
> 10% = 20 pontos
< 10% = 10 pontos
```

### 📊 Classificação Final

| Pontuação | Perfil | Descrição |
|-----------|--------|-----------|
| 70-100 | 🔴 **Agressivo** | Busca alta rentabilidade, aceita maiores riscos |
| 40-69 | 🟡 **Moderado** | Equilíbrio entre segurança e rentabilidade |
| 0-39 | 🟢 **Conservador** | Prioriza segurança e liquidez |

### 🎯 Exemplo Prático

```
Cliente fez:
- 12 simulações de FUNDO (R$ 10.000 cada)

Cálculo:
• Volume: R$ 120.000 → 30 pontos
• Frequência: 12 operações → 15 pontos
• Rentabilidade média: 18% → 50 pontos

TOTAL: 95 pontos = AGRESSIVO ✅
```

---

## 💡 Exemplos de Uso

### Cenário 1: Cliente Conservador

```bash
# 1. Criar investimentos conservadores
POST /api/investimentos
{
  "clienteId": 100,
  "tipo": "CDB",
  "valor": 5000,
  "rentabilidade": 0.12
}

# 2. Fazer simulações conservadoras
POST /api/simular-investimento (3x CDB)

# 3. Verificar perfil
GET /api/perfil-risco/100
# Resultado: Conservador (30 pontos)

# 4. Ver produtos recomendados
GET /api/produtos-recomendados/cliente/100
# Retorna: Apenas produtos de Risco "Baixo"
```

### Cenário 2: Cliente Agressivo

```bash
# 1. Fazer múltiplas simulações de alto risco
POST /api/simular-investimento (15x FUNDO, R$ 10k cada)

# 2. Verificar perfil
GET /api/perfil-risco/200
# Resultado: Agressivo (90 pontos)

# 3. Ver produtos recomendados
GET /api/produtos-recomendados/cliente/200
# Retorna: TODOS os produtos, incluindo Alto risco
```

### Cenário 3: Relatório Mensal

```bash
# Consultar simulações de novembro
GET /api/simulacoes/por-produto-dia?dataInicio=2025-11-01&dataFim=2025-11-30

# Resposta:
{
  "periodo": {
    "inicio": "2025-11-01",
    "fim": "2025-11-30"
  },
  "total": 150,
  "dados": [...]
}
```

---

## 🧪 Testes

### Testes Manuais via Swagger

1. Acesse: `http://localhost:5000`
2. Clique em **Authorize** 🔒
3. Cole o token: `Bearer {seu-token}`
4. Teste todos os endpoints interativamente

### Testes via cURL

```bash
# Teste completo
./scripts/test-api.sh
```

### Testes via Postman

1. Importe a collection: `postman/CAIXA-Investimentos.json`
2. Configure a variável `token` após o login
3. Execute os testes sequencialmente

### Dados de Teste Pré-cadastrados

**Usuário Admin:**
```
Username: admin
Password: admin123
```

**Cliente com Histórico:**
```
ClienteId: 123
- 3 investimentos reais
- Perfil: Moderado
```

**Produtos Disponíveis:**
```
- CDB Caixa 2026 (12% a.a.)
- LCI Caixa Habitacional (10% a.a.)
- LCA Caixa Agro (10.5% a.a.)
- Tesouro Selic 2027 (11% a.a.)
- Tesouro IPCA+ 2035 (14% a.a.)
- Fundo Multimercado Caixa (18% a.a.)
- Fundo de Renda Fixa (13% a.a.)
```

---

## 📁 Estrutura do Projeto

```
CaixaInvestimentos/
├── Controllers/              # Endpoints da API
│   ├── AuthController.cs
│   └── InvestimentoController.cs
├── Data/                     # Contexto e Seeder
│   ├── InvestimentosContext.cs
│   └── DatabaseSeeder.cs
├── DTOs/                     # Objetos de transferência
│   ├── LoginRequest.cs
│   ├── SimulacaoRequest.cs
│   └── ...
├── Models/                   # Entidades do banco
│   ├── Produto.cs
│   ├── Simulacao.cs
│   ├── Investimento.cs
│   └── ...
├── Services/                 # Lógica de negócio
│   ├── Interfaces/
│   ├── InvestimentoService.cs
│   ├── PerfilRiscoService.cs
│   └── ...
├── Program.cs               # Configuração da aplicação
├── appsettings.json         # Configurações
├── Dockerfile               # Container Docker
├── docker-compose.yml       # Orquestração
└── README.md               # Este arquivo
```

---

## 🗄️ Banco de Dados

### Tabelas

**Produtos** - Catálogo de investimentos
```sql
CREATE TABLE Produtos (
    Id INTEGER PRIMARY KEY,
    Nome TEXT,
    Tipo TEXT,
    Rentabilidade REAL,
    Risco TEXT,
    LiquidezDias REAL,
    Ativo BOOLEAN
);
```

**Simulacoes** - Histórico de simulações
```sql
CREATE TABLE Simulacoes (
    Id INTEGER PRIMARY KEY,
    ClienteId INTEGER,
    Produto TEXT,
    ValorInvestido REAL,
    ValorFinal REAL,
    PrazoMeses INTEGER,
    DataSimulacao TEXT,
    TipoProduto TEXT,
    Rentabilidade REAL
);
```

**Investimentos** - Investimentos reais
```sql
CREATE TABLE Investimentos (
    Id INTEGER PRIMARY KEY,
    ClienteId INTEGER,
    Tipo TEXT,
    Valor REAL,
    Rentabilidade REAL,
    Data TEXT
);
```

**Telemetrias** - Métricas de performance
```sql
CREATE TABLE Telemetrias (
    Id INTEGER PRIMARY KEY,
    NomeServico TEXT,
    TempoRespostaMs INTEGER,
    Timestamp TEXT,
    Sucesso BOOLEAN
);
```

**Usuarios** - Autenticação
```sql
CREATE TABLE Usuarios (
    Id INTEGER PRIMARY KEY,
    Username TEXT UNIQUE,
    Password TEXT,
    Role TEXT
);
```

### Visualizar o Banco

Use o [DB Browser for SQLite](https://sqlitebrowser.org/):

1. Baixe e instale
2. Abra o arquivo: `bin/Debug/net8.0/investimentos.db`
3. Navegue pelas tabelas

---

## 🐳 Deploy com Docker

### Build da Imagem

```bash
docker build -t caixa-investimentos:latest .
```

### Executar Container

```bash
docker run -d \
  -p 5000:80 \
  -v $(pwd)/data:/app/data \
  --name caixa-api \
  caixa-investimentos:latest
```

### Docker Compose (Recomendado)

```bash
# Iniciar
docker-compose up -d

# Ver logs
docker-compose logs -f

# Parar
docker-compose down

# Parar e remover volumes
docker-compose down -v
```

### Variáveis de Ambiente

```bash
# .env file
ASPNETCORE_ENVIRONMENT=Production
JWT_KEY=sua_chave_secreta_aqui
DATABASE_PATH=/app/data/investimentos.db
```

---

## 🎨 Melhorias Futuras

### Backend
- [ ] Testes unitários com xUnit
- [ ] Testes de integração
- [ ] Migrations do EF Core
- [ ] Cache com Redis
- [ ] Rate limiting
- [ ] Logs estruturados (Serilog)
- [ ] Health checks
- [ ] CORS configurável

### Funcionalidades
- [ ] Webhook para notificações
- [ ] Export de relatórios (PDF/Excel)
- [ ] Gráficos de evolução
- [ ] Comparação de produtos
- [ ] Alertas de oportunidades
- [ ] Calculadora de IR

### DevOps
- [ ] CI/CD com GitHub Actions
- [ ] Deploy em Azure/AWS
- [ ] Monitoramento com Application Insights
- [ ] Backup automático do banco

---

## 🤝 Contribuindo

Contribuições são bem-vindas!

1. Fork o projeto
2. Crie uma branch: `git checkout -b feature/nova-funcionalidade`
3. Commit suas mudanças: `git commit -m 'Adiciona nova funcionalidade'`
4. Push para a branch: `git push origin feature/nova-funcionalidade`
5. Abra um Pull Request

### Padrões de Código

- Use **C# Conventions**
- Documente métodos públicos
- Escreva testes para novas features
- Siga o padrão de commits: [Conventional Commits](https://www.conventionalcommits.org/)

---

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

---
