# Migrations

Estrutura preparada para usar Entity Framework Core migrations.

Comandos esperados:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/Marcai.Infrastructure --startup-project src/Marcai.Api
dotnet ef database update --project src/Marcai.Infrastructure --startup-project src/Marcai.Api
```

Observacao:

- o `DbContext` esta em `src/Marcai.Infrastructure/Persistence/MarcaiDbContext.cs`
- a factory para design-time esta em `src/Marcai.Infrastructure/Persistence/DesignTime/MarcaiDbContextFactory.cs`
- a connection string inicial esta em `src/Marcai.Api/appsettings.json`
