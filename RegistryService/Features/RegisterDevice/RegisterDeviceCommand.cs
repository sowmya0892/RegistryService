using MediatR;
using RegistryService.Models;

namespace RegistryService.Features.RegisterDevice
{
    /// <summary>
    /// Register Device Command
    /// </summary>
    /// <seealso cref="MediatR.IRequest&lt;RegistryService.Features.RegisterDevice.RegisterDeviceResponse&gt;" />
    public class RegisterDeviceCommand : IRequest<RegisterDeviceResponse>
    {
        public string DeviceId { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string Owner { get; set; } = null!;
        public int StatusId { get; set; }                
        public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
