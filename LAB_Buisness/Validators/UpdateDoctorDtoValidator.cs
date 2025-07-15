using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public DoctorDtoValidator()
        {
            RuleFor(x => x.UpdatePeopleDto)
                .SetValidator(new UpdatePeopleDtoValidator());

            RuleFor(x => x.SpecialzeID)
                .Must(spec => spec > 0)
                .NotEmpty().WithMessage("تخصص الطبيب مطلوب.");
        }
    }
}

