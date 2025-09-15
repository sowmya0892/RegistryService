
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RegistryService.MigrationRunner.Models;


namespace RegistryService.MigrationRunner.Extensions
{
    public static class DbContextOptionsBuilderExtensions
    {
        public static void ConfigureFromAppSettings(this DbContextOptionsBuilder builder, AppSettings settings)
        {
            var connectionStringBuilder = new NpgsqlConnectionStringBuilder
            {
                Host = settings?.DatabaseConfig?.Host,
                Port = settings?.DatabaseConfig?.Port ?? 0,
                Database = settings?.DatabaseConfig?.Database,
                Username = settings?.DatabaseConfig?.Username,
                Password = settings?.DatabaseConfig?.Password,
                SslMode = settings?.DatabaseConfig?.RequireSsl ?? false ? SslMode.Require : SslMode.Prefer
            };
            builder.UseNpgsql(connectionStringBuilder.ConnectionString);
        }
    }
}
