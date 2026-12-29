using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence
{
    public class PostgreSqlDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlDbContext>
    {
        public PostgreSqlDbContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();
            var webApiPath = Path.Combine(basePath, "WebAPI");
            if (Directory.Exists(webApiPath))
            {
                basePath = webApiPath;
            } else if (Directory.Exists(Path.Combine(basePath, "../WebAPI")))
            {
                basePath = Path.Combine(basePath, "../WebAPI");
            }
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
            var connectionString = configuration.GetConnectionString("StringConnection");
            if (string.IsNullOrEmpty(connectionString) ||
                connectionString.Contains("MSSQLLocalDB") ||
                connectionString.Contains("Trusted_Connection") ||
                configuration["Provider"] != "PostgreSql")
            {
                connectionString = "Host=localhost;Database=anhemmotor;Username=postgres;Password=postgres;";
            }
            var builder = new DbContextOptionsBuilder<PostgreSqlDbContext>();
            builder.UseNpgsql(connectionString, b => b.MigrationsAssembly(typeof(PostgreSqlDbContextFactory).Assembly.GetName().Name));
            return new PostgreSqlDbContext(builder.Options);
        }
    }
}
