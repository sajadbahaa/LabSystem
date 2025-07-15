using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class AddPatientDtoValidator : AbstractValidator<AddPatientDto>
    {
        public AddPatientDtoValidator()
        {
            RuleFor(x => x.AddPersonDto)
                .SetValidator(validator:new AddPeopleDtoValidator());

            RuleFor(x => x.PatientCode)
                .NotEmpty().WithMessage("كود المريض مطلوب.")
                .MaximumLength(25).WithMessage("كود المريض لا يجب أن يتجاوز 25 حرف.");

            RuleFor(x => x.BloodTypeID)
                .InclusiveBetween((byte)1, (byte)8)
                .WithMessage("نوع الدم يجب أن يكون بين 1 و 8.");

        }
    }
}
