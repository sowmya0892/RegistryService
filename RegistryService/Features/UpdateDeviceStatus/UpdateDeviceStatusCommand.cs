using MediatR;

namespace RegistryService.Features.UpdateDeviceStatus
{
    /// <summary>
    /// Update Device Status Command
    /// </summary>
    public class UpdateDeviceStatusCommand : IRequest<UpdateDeviceStatusResponse>
    {
        /// <summary>
        /// Gets or sets the device identifier.
        /// </summary>
        /// <value>
        /// The device identifier.
        /// </value>
        public string DeviceId { get; set; }

        /// <summary>
        /// Gets or sets the status code.
        /// </summary>
        /// <value>
        /// The status code.
        /// </value>
        public string StatusCode { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDeviceStatusCommand"/> class.
        /// </summary>
        /// <param name="deviceId">The device identifier.</param>
        /// <param name="statusCode">The status code.</param>
        public UpdateDeviceStatusCommand(string deviceId, string statusCode)
        {
            DeviceId = deviceId;
            StatusCode = statusCode;
        }
    }
}
