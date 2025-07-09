
using FluentValidation;
using LAB_Buisness.DTOs.People;

namespace LAB_Buisness.Validators
{
    public class PeopleDtoValidator : AbstractValidator<PeopleFindDto>
    {
        public PeopleDtoValidator()
        {
            RuleFor(x => x.PersonName)
             .NotEmpty().WithMessage("الاسم الكامل مطلوب")
             .MaximumLength(50).WithMessage("الاسم لا يجب أن يتجاوز 50 حرف");

            RuleFor(x => x.Phone)
               .NotEmpty().WithMessage("رقم الهاتف مطلوب")
               .MaximumLength(11).WithMessage("رقم الهاتف لا يتجاوز 11 رقم")
               .Matches(@"^07\d{9}$").WithMessage("رقم الهاتف غير صالح (مثال: 078XXXXXXXX)");

            RuleFor(x => x.Birth).NotEmpty().WithMessage("تاريخ الميلاد مطلوب")
                .LessThan(DateTime.Now).WithMessage("تاريخ الميلاد يجب أن يكون في الماضي");

            RuleFor(x => x.Gender)
             .NotEmpty().WithMessage("الجنس مطلوب")
             .Must(g => g == 0 || g == 1).WithMessage("القيمة يجب أن تكون  0=ذكر أو  1=أنثى فقط");
        }
    }
}
