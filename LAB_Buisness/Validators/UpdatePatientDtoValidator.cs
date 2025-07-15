using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
    {
        public UpdatePatientDtoValidator()
        {
            RuleFor(x => x.UpdatePeopleDto)
                .SetValidator(new UpdatePeopleDtoValidator());

            RuleFor(x => x.PatientCode)
                .NotEmpty().WithMessage("كود المريض مطلوب.")
                .MaximumLength(25).WithMessage("كود المريض لا يجب أن يتجاوز 25 حرف.");


            RuleFor(x => x.BloodTypeID)
                .InclusiveBetween((byte)1, (byte)8)
                .WithMessage("نوع الدم يجب أن يكون بين 1 و 8.");
        }
    }
}
