using Microsoft.EntityFrameworkCore;

namespace ERP.API.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, EfConfigurationAssemblies configAssemblies) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var assembly in configAssemblies.Assemblies)
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
    }
}
