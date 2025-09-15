using MediatR;

namespace RegistryService.Features.GetDevice
{
    /// <summary>
    /// Get Device Command
    /// </summary>
    public class GetDeviceCommand : IRequest<GetDeviceResponse>
    {
        /// <summary>
        /// Gets or sets the device identifier.
        /// </summary>
        /// <value>
        /// The device identifier.
        /// </value>
        public string DeviceId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeviceCommand"/> class.
        /// </summary>
        /// <param name="deviceId">The device identifier.</param>
        public GetDeviceCommand(string deviceId)
        {
            DeviceId = deviceId;
        }
    }
}
