using FluentValidation;

namespace RegistryService.Features.RegisterDevice
{
    /// <summary>
    /// Register Device Validator
    /// </summary>
    /// <seealso cref="FluentValidation.AbstractValidator&lt;RegistryService.Features.RegisterDevice.RegisterDeviceCommand&gt;" />
    public class RegisterDeviceValidator : AbstractValidator<RegisterDeviceCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterDeviceValidator"/> class.
        /// </summary>
        public RegisterDeviceValidator()
        {
            RuleFor(x => x.DeviceId)
           .NotEmpty().WithMessage("DeviceId is required")
           .MaximumLength(100);

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required")
                .MaximumLength(50);

            RuleFor(x => x.Owner)
                .NotEmpty().WithMessage("Owner is required")
                .MaximumLength(100);
        }
    }
}
