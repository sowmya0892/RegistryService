using System.Text.Json;

namespace RegistryService.Data.Entities
{
    /// <summary>
    /// Device
    /// </summary>
    public class Device
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string DeviceId { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string Owner { get; set; } = null!;
        public int StatusId { get; set; }                 // FK → DeviceStatus
        public DeviceStatus? Status { get; set; }

        public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
