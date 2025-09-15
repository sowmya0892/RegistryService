using FluentValidation;

namespace RegistryService.Features.GetDevice
{
    /// <summary>
    /// Get Device Validator
    /// </summary>
    /// <seealso cref="FluentValidation.AbstractValidator&lt;RegistryService.Features.GetDevice.GetDeviceCommand&gt;" />
    public class GetDeviceValidator : AbstractValidator<GetDeviceCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GetDeviceValidator"/> class.
        /// </summary>
        public GetDeviceValidator()
        {
            RuleFor(x => x.DeviceId).NotEmpty().MaximumLength(100);
        }
    }
}
