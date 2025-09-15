using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RegistryService.Data.DBContext;
using RegistryService.MigrationRunner.Extensions;
using RegistryService.MigrationRunner.Models;


namespace RegistryService.MigrationRunner
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var environment = Environment.GetEnvironmentVariable(MigrationConstants.AspCoreEnv);
                Console.WriteLine($"Environment: {environment}");

                var config = new ConfigurationBuilder()
                    .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "RegistryService.WebApi"))
                    .AddJsonFile("appsettings.json", optional: true)
                    .AddJsonFile($"appsettings.{environment}.json", optional: true)
                    .AddEnvironmentVariables()                    
                    .Build();

                var hostApp = Host.CreateDefaultBuilder(args)
                    .ConfigureServices(services =>
                    {
                        services.AddDbContext<RegistryDbContext>((provider, options) =>
                        {
                            var appSettings = new AppSettings
                            {
                                DatabaseConfig = config.GetSection("DatabaseConfig").Get<DatabaseConfiguration>()
                            };
                            options.ConfigureFromAppSettings(appSettings);
                        });
                    })
                    .Build();

                using var scope = hostApp.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<RegistryDbContext>();

                Console.WriteLine("Running EF Core migrations...");
                db.Database.Migrate();
                Console.WriteLine("Migrations completed successfully.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Migration failed: {ex.Message}");
                Environment.Exit(1); // Fail the pipeline if error occurs
            }
        }
    }
}
