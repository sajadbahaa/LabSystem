
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators;

public class DeviceAndAnalysisValidator : AbstractValidator<DeviceAndAnalysisDto>
{

    public DeviceAndAnalysisValidator()
    {
        RuleFor(x => x.DeviceID)
             .Must(id => id > 0).WithMessage("Device ID must be greater than 0.");

        RuleFor(x => x.AnalysisID)
            .Must(id => id > 0).WithMessage("Analysis ID must be greater than 0.");

    }
}