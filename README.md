# DiversityApi – Monitoramento de Diversidade

API REST em ASP.NET Core 8 para monitorar diversidade em departamentos de uma empresa, integrada a banco Oracle. A aplicação permite gerenciar departamentos e funcionários, calcular indicadores básicos de diversidade e registrar auditoria de eventos importantes.

## Tecnologias

- .NET 8 / ASP.NET Core 8 (Web API com Controllers)
- Entity Framework Core 8 com provider Oracle
- Oracle Database (tabelas DIV_*)
- Autenticação JWT Bearer
- xUnit para testes automatizados
- Docker (Dockerfile para execução da API em container)

## Arquitetura

O projeto segue uma organização em camadas, aproximando-se de MVVM para API:

- **Domain**: entidades de domínio (`Departamento`, `Funcionario`, `LogAuditoriaDiversidade`, etc).
- **Data**: `AppDbContext` e mapeamentos EF Core para as tabelas Oracle.
- **ViewModels**: DTOs de entrada/saída usados pelos controllers.
- **Controllers**: endpoints RESTful (Departamentos, Funcionarios, Auth).
- **Tests**: projeto `DiversityApi.Tests` com testes xUnit dos controllers.

## Endpoints principais

### Departamentos

- **GET** `/api/departamentos?page=1&pageSize=10`  
  Lista departamentos com paginação. O header `X-Total-Count` informa o total de registros.

- **POST** `/api/departamentos`  
  Cria um novo departamento.  
  Exemplo de corpo:

{
"idDepto": 101,
"nomeDepto": "Departamento de Diversidade"
}

text

### Funcionários

- **GET** `/api/funcionarios?page=1&pageSize=10`  
Lista funcionários com paginação, incluindo o nome do departamento.

- **POST** `/api/funcionarios`  
Cria funcionário vinculado a um departamento.  
Endpoint protegido com autenticação JWT (`[Authorize]`).  
Ao criar, grava um registro de auditoria em `DIV_LOG_AUDITORIA_DIVERSIDADE`.

### Resumo de diversidade por departamento

- **GET** `/api/departamentos/{id}/diversidade-resumo`  
Retorna:

{
"idDepto": 101,
"nomeDepto": "Departamento de Diversidade",
"totalFuncionarios": 3,
"totalPcd": 1,
"percentualPcd": 33.33
}

text

### Autenticação

- **POST** `/api/auth/login`  
Exemplo de corpo:

{
"username": "admin",
"password": "123"
}

text

Retorna:

{
"token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}

text

Use o token nos endpoints protegidos com:

Authorization: Bearer <token>

text

## Configuração

A string de conexão com o Oracle é lida de `ConnectionStrings:OracleConnection` (appsettings) ou de variável de ambiente equivalente.

Exemplo de `appsettings.json`:

"ConnectionStrings": {
"OracleConnection": "User Id=USUARIO;Password=SENHA;Data Source=HOST:1521/SERVICO;"
},
"Jwt": {
"Key": "minha-chave-super-secreta-para-trabalho-dotnet-fiap",
"Issuer": "DiversityApi",
"Audience": "DiversityApiClients",
"ExpiresInMinutes": 60
}

text

## Docker

O arquivo `Dockerfile` está na raiz do projeto `DiversityApi`.

Exemplos de uso (em ambiente com Docker instalado):

Build da imagem
docker build -t diversity-api .

Execução da API, apontando para o Oracle
docker run -p 8080:8080
-e "ConnectionStrings__OracleConnection=User Id=USUARIO;Password=SENHA;Data Source=HOST:1521/SERVICO;"
diversity-api

text

A API ficará disponível em `http://localhost:8080`.

## Migrações (EF Core)

O modelo de dados está mapeado no `AppDbContext` para as tabelas Oracle existentes (DIV_DEPARTAMENTOS, DIV_FUNCIONARIOS, DIV_LOG_AUDITORIA_DIVERSIDADE, etc.).  
Em um ambiente com ferramenta de migrações (`dotnet-ef` ou Package Manager Console) é possível gerar e aplicar migrações EF Core a partir desse contexto.

## Testes

O projeto `DiversityApi.Tests` contém testes com xUnit:

- Testes para verificar que endpoints como `GET /api/departamentos` e `GET /api/funcionarios` retornam HTTP 200.
- Os testes utilizam um banco em memória (InMemory) para não depender do Oracle durante sua execução.
