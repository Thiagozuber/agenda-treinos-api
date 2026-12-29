# Agenda de Treinos API

[![CI](https://github.com/thiagozuber/agenda-treinos-api/actions/workflows/ci.yml/badge.svg)](https://github.com/thiagozuber/agenda-treinos-api/actions/workflows/ci.yml)

API REST em .NET 8 para gestão de alunos, exercícios, treinos e check-ins, construída como projeto de vitrine por [Thiago Zuber](https://github.com/thiagozuber), desenvolvedor .NET e personal trainer. O domínio é real, mas nenhum dado ou código de produto em produção está aqui: todos os exemplos são fictícios.

## O que a API faz

- CRUD de alunos e exercícios, com validação de entrada e e-mail único por aluno.
- Criação de treino com lista ordenada de exercícios, séries e repetições.
- Troca de exercício por equivalente do mesmo grupo muscular, regra comum quando um equipamento está ocupado ou um movimento incomoda.
- Registro de check-in e histórico por aluno.
- Autenticação JWT com login de demonstração e documentação Swagger com botão de autorização.
- Respostas de erro padronizadas no formato `{ "erro": "mensagem" }`.

## Arquitetura

```
src/AgendaTreinos.Api/
  Controllers/   endpoints HTTP, finos, sem regra de negócio
  Services/      regras de negócio (TreinoService)
  Domain/        entidades: Aluno, Exercicio, Treino, TreinoExercicio, CheckIn
  Data/          DbContext do Entity Framework Core
  Dtos/          contratos de entrada e saída com validação
tests/AgendaTreinos.Tests/
                 testes xUnit das regras principais com EF InMemory
```

Decisões técnicas:

- **Regra de negócio em serviço, não no controller.** `TreinoService` concentra criação de treino, troca de exercício equivalente e check-in, e é testado diretamente.
- **DTOs separados das entidades.** A API nunca expõe o modelo do banco.
- **SQL Server via Docker.** A connection string vem de variável de ambiente; os valores no repositório são só de demonstração local.
- **`EnsureCreated` em vez de migrations nesta vitrine.** Sobe com um comando para quem clona. Em produção, o caminho correto é migrations versionadas do EF Core, e o código está comentado nesse ponto.
- **Seed de exercícios fictícios** na primeira execução, para a API já responder algo útil.

## Como rodar

Com Docker, um comando sobe API e SQL Server:

```bash
docker compose up --build
```

A API fica em `http://localhost:8080` e o Swagger em `http://localhost:8080/swagger`.

Sem Docker, com .NET 8 SDK e um SQL Server acessível:

```bash
dotnet run --project src/AgendaTreinos.Api
```

Testes:

```bash
dotnet test
```

## Exemplos de requisição

Login de demonstração, configurável pelas variáveis `DemoUser__Username` e `DemoUser__Password`:

```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"usuario":"demo","senha":"demo123"}'
```

Criar aluno, usando o token retornado:

```bash
curl -X POST http://localhost:8080/api/alunos \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"nome":"Aluno Exemplo","email":"aluno@exemplo.com"}'
```

Criar treino:

```bash
curl -X POST http://localhost:8080/api/treinos \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"alunoId":1,"nome":"Treino A","exercicios":[{"exercicioId":1,"series":4,"repeticoes":10},{"exercicioId":3,"series":3,"repeticoes":12}]}'
```

Trocar exercício por equivalente do mesmo grupo muscular:

```bash
curl -X PUT http://localhost:8080/api/treinos/1/exercicios/1/trocar \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"novoExercicioId":2}'
```

Registrar check-in e ver o histórico:

```bash
curl -X POST http://localhost:8080/api/checkins \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"alunoId":1,"treinoId":1,"observacao":"Treino concluído"}'

curl http://localhost:8080/api/alunos/1/historico \
  -H "Authorization: Bearer SEU_TOKEN"
```

## Configuração

Variáveis de ambiente reconhecidas, com valores de demonstração em `.env.example`:

| Variável | Uso |
|---|---|
| `ConnectionStrings__Default` | connection string do SQL Server |
| `Jwt__Key` | chave de assinatura do token, troque em produção |
| `DemoUser__Username` / `DemoUser__Password` | login de demonstração |
| `MSSQL_SA_PASSWORD` | senha do SQL Server no docker-compose |

## Stack

C# · .NET 8 · ASP.NET Core Web API · Entity Framework Core · SQL Server · JWT · Swagger (Swashbuckle) · xUnit · Docker · GitHub Actions
