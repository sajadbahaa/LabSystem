using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class AddPeopleDtoValidator : AbstractValidator<AddPeopleDto>
    {
        public AddPeopleDtoValidator()
        {

            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("الاسم الكامل مطلوب")
           .MaximumLength(50).WithMessage("الاسم لا يجب أن يتجاوز 50 حرف");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .MaximumLength(11).WithMessage("رقم الهاتف لا يتجاوز 11 رقم")
                .Matches(@"^07\d{9}$").WithMessage("رقم الهاتف غير صالح (مثال: 078XXXXXXXX)");

            RuleFor(x => x.Age)
                .Must(age => age >= 0 && age <= 120)
                .WithMessage("العمر يجب أن يكون بين 0 و 120");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("الجنس مطلوب")
                .Must(g => g == 0 || g == 1)
                .WithMessage("القيمة يجب أن تكون 0=ذكر أو 1=أنثى فقط");

            RuleFor(x => x.Address)
                .MaximumLength(50).WithMessage("العنوان لا يجب أن يتجاوز 50 حرف")
                .When(x => !string.IsNullOrEmpty(x.Address));
        }
    }
}
