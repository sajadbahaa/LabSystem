using FluentValidation;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Validators
{
    public class DevicesDtoValidator : AbstractValidator<Devices>
    {
        public DevicesDtoValidator()
        {
            RuleFor(device => device.DeviceName)
                .NotEmpty().WithMessage("Device Name cannot be empty.")
                .MaximumLength(100).WithMessage("Device Name cannot exceed 100 characters.");
        }
    }
}
