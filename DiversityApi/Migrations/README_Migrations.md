MIGRATIONS (EF CORE + ORACLE)

O projeto DiversityApi utiliza Entity Framework Core para mapear o modelo de domínio
para um banco Oracle já existente, com tabelas como:

- DIV_DEPARTAMENTOS
- DIV_FUNCIONARIOS
- DIV_LOG_AUDITORIA_DIVERSIDADE
- DIV_METAS_DIVERSIDADE
- DIV_VAGAS
- DIV_CANDIDATOS_VAGA

O mapeamento dessas tabelas é feito via AppDbContext (pasta Data), utilizando o
provider Oracle.EntityFrameworkCore.

Em um ambiente onde a ferramenta de migrações do EF Core (dotnet-ef ou
Package Manager Console) esteja disponível e funcional, é possível gerar
migrações a partir do modelo atual com os comandos padrão, por exemplo:

- dotnet ef migrations add InitialCreate
- dotnet ef database update

Nesta entrega, o banco Oracle é criado e mantido diretamente no servidor
da instituição, e esta pasta serve para indicar que o projeto está pronto
para utilizar migrations, caso o avaliador deseje gerar e aplicar as
migrações a partir do AppDbContext.