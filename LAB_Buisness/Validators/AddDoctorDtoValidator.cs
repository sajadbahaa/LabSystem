using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class AddDoctorDtoValidator : AbstractValidator<AddDoctorDto>
    {
        public AddDoctorDtoValidator()
        {
            RuleFor(x => x.AddPersonDto)
                .SetValidator(new AddPeopleDtoValidator());

            RuleFor(x => x.SpeciliazeID).
                Must(spec => spec > 0)
                .WithMessage("القيمة يجب أن تكون 0=ذكر أو 1=أنثى فقط");
        }
    }
}

