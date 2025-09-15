using FluentValidation;

namespace RegistryService.Features.UpdateDeviceStatus
{
    /// <summary>
    /// Update Device Status Validator
    /// </summary>
    /// <seealso cref="FluentValidation.AbstractValidator&lt;RegistryService.Features.UpdateDeviceStatus.UpdateDeviceStatusCommand&gt;" />
    public class UpdateDeviceStatusValidator : AbstractValidator<UpdateDeviceStatusCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDeviceStatusValidator"/> class.
        /// </summary>
        public UpdateDeviceStatusValidator()
        {
            RuleFor(x => x.DeviceId).NotEmpty().MaximumLength(100);
            RuleFor(x => x.StatusCode).NotEmpty().MaximumLength(50);
        }
    }
}

