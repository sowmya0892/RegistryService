using RegistryService.Data.Entities;

namespace RegistryService.Models
{
    public class DeviceModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string DeviceId { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string Owner { get; set; } = null!;     
        public int StatusId { get; set; }                
      
        public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
