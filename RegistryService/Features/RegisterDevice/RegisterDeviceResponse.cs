using RegistryService.Models;

namespace RegistryService.Features.RegisterDevice
{
    /// <summary>
    /// RegisterDeviceResponse
    /// </summary>
    public class RegisterDeviceResponse
    {
        /// <summary>
        /// Gets the device model.
        /// </summary>
        /// <value>
        /// The device model.
        /// </value>
        public DeviceModel? deviceModel { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterDeviceResponse"/> class.
        /// </summary>
        /// <param name="deviceModel">The device model.</param>
        public RegisterDeviceResponse(DeviceModel? deviceModel) { 
            this.deviceModel = deviceModel;
        }
    }
}
