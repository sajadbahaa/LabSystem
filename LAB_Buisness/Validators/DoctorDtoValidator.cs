using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DoctorDtoValidator : AbstractValidator<DoctorsDto>
    {
        public DoctorDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم الطبيب مطلوب.")
                .MaximumLength(50).WithMessage("اسم الطبيب يجب ألا يتجاوز 50 حرف.");

            RuleFor( x => (int)x.Gender)
                .InclusiveBetween(0, 1).WithMessage("الجنس غير صالح. يجب أن يكون 0 (ذكر) أو 1 (أنثى).");

            RuleFor(x => (int) x.Age)
                .InclusiveBetween(20, 80).WithMessage("عمر الطبيب يجب أن يكون بين 20 و 80.");

            RuleFor(x => (int)x.SpeciliazeID)
                .NotEqual((ushort)0).WithMessage("تخصص الطبيب مطلوب.");

            RuleFor(x => x.Phone)
    .NotEmpty().WithMessage("رقم الهاتف مطلوب.")
    .Matches(@"^\d{11}$").WithMessage("رقم الهاتف يجب أن يحتوي على 11 رقمًا بالضبط.");

            //RuleFor(x => x.CreateAt)
            //    .NotEmpty().WithMessage("تاريخ الإضافة مطلوب.");
        }
    }
}

