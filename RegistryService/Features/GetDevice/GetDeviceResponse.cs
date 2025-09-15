using RegistryService.Models;

namespace RegistryService.Features.GetDevice
{
    /// <summary>
    /// Get Device Response
    /// </summary>
    public class GetDeviceResponse
    {
        /// <summary>
        /// Gets the device model.
        /// </summary>
        /// <value>
        /// The device model.
        /// </value>
        public DeviceModel? deviceModel { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeviceResponse"/> class.
        /// </summary>
        /// <param name="deviceModel">The device model.</param>
        public GetDeviceResponse(DeviceModel? deviceModel)
        {
            this.deviceModel = deviceModel;
        }
    }
}
