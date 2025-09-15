

namespace RegistryService.MigrationRunner.Models
{
    /// <summary>
    /// Database Configuration
    /// </summary>
    public class DatabaseConfiguration
    {
        public string? Host { get; set; }
        public int Port { get; set; }
        public string? Database { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public bool RequireSsl { get; set; }
    }
}
