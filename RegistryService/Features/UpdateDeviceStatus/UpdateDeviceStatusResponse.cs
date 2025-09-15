using RegistryService.Models;

namespace RegistryService.Features.UpdateDeviceStatus
{
    /// <summary>
    /// Update Device Status Response
    /// </summary>
    public class UpdateDeviceStatusResponse
    {
        /// <summary>
        /// Gets the device model.
        /// </summary>
        /// <value>
        /// The device model.
        /// </value>
        public DeviceModel? deviceModel { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDeviceStatusResponse"/> class.
        /// </summary>
        /// <param name="deviceModel">The device model.</param>
        public UpdateDeviceStatusResponse(DeviceModel deviceModel)
        {
            this.deviceModel = deviceModel;
        }
    }
}
