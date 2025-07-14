using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DevicesDtoValidator : AbstractValidator<DevicesDto>
    {
        public DevicesDtoValidator()
        {
            RuleFor(device => device.DeviceName)
                .NotEmpty().WithMessage("Device Name cannot be empty.")
                .MaximumLength(100).WithMessage("Device Name cannot exceed 100 characters.");
        }
    }
}
