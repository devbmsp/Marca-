using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Marcai.Infrastructure.Persistence.DesignTime;

public sealed class MarcaiDbContextFactory : IDesignTimeDbContextFactory<MarcaiDbContext>
{
    public MarcaiDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MarcaiDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=MarcaiDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;");

        return new MarcaiDbContext(optionsBuilder.Options);
    }
}
