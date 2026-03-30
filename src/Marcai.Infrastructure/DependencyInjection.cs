using Marcai.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Marcai.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=localhost,1433;Database=MarcaiDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;";

        services.AddDbContext<MarcaiDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
