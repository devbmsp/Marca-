# Marcai API

Esqueleto de API em C#/.NET 8 para o projeto **Marcai**, separado do front-end e preparado para evoluir depois.

## O que foi deixado pronto

- estrutura em camadas
- models principais do dominio
- controllers basicos ainda sem implementacao real
- `DbContext` com Entity Framework Core
- configuracoes de mapeamento
- factory para rodar migrations
- connection string inicial de exemplo

## Arquitetura

- `src/Marcai.Api`: controllers e bootstrap da API
- `src/Marcai.Application`: requests basicos para entrada da API
- `src/Marcai.Domain`: entidades centrais do sistema
- `src/Marcai.Infrastructure`: `DbContext`, configuracoes EF Core e base para migrations

## Models criados

- `Customer`
- `ServiceOffering`
- `AvailabilitySlot`
- `Appointment`

## Controllers criados

- `CustomersController`
- `ServicesController`
- `AvailabilitySlotsController`
- `AppointmentsController`
- `HealthController`

Observacao: os endpoints de negocio retornam `501 Not Implemented` de proposito. Eles servem apenas como esqueleto inicial.

## Banco de dados e migrations

A estrutura de banco foi preparada com Entity Framework Core.

Arquivos principais:

- [`MarcaiDbContext.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/MarcaiDbContext.cs)
- [`MarcaiDbContextFactory.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/DesignTime/MarcaiDbContextFactory.cs)
- [`CustomerConfiguration.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/Configurations/CustomerConfiguration.cs)
- [`ServiceOfferingConfiguration.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/Configurations/ServiceOfferingConfiguration.cs)
- [`AvailabilitySlotConfiguration.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/Configurations/AvailabilitySlotConfiguration.cs)
- [`AppointmentConfiguration.cs`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Persistence/Configurations/AppointmentConfiguration.cs)
- [`README.md`](/Users/bm/bruno/TCC/Marca-/src/Marcai.Infrastructure/Migrations/README.md)

Comandos esperados para migrations:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/Marcai.Infrastructure --startup-project src/Marcai.Api
dotnet ef database update --project src/Marcai.Infrastructure --startup-project src/Marcai.Api
```

## Como executar

```bash
dotnet restore Marcai.sln
dotnet run --project src/Marcai.Api/Marcai.Api.csproj --launch-profile http
```

Base URL local:

```text
http://localhost:5087
```

Swagger:

```text
http://localhost:5087/swagger
```

Mais detalhes da base usada para modelagem em [`sprint-1.md`](/Users/bm/bruno/TCC/Marca-/docs/sprint-1.md).
