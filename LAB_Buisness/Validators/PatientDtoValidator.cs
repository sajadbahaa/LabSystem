using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class PatientDtoValidator : AbstractValidator<PatientDto>
    {
        public PatientDtoValidator()
        {
            RuleFor(x => x.PersonName)
                .NotEmpty().WithMessage("اسم الشخص مطلوب.")
                .MaximumLength(50).WithMessage("اسم الشخص لا يجب أن يتجاوز 50 حرف.");

            RuleFor(x => x.Gender)
                .Must(g => g == 0 || g == 1)
                .WithMessage("الجنس يجب أن يكون 0=ذكر أو 1=أنثى فقط.");

            RuleFor(x => x.Age)
                    .LessThanOrEqualTo((byte)120)
                    .WithMessage("العمر يجب أن يكون بين 0 و 120 سنة.");

            RuleFor(x => x.BloodTypeName)
                .NotEmpty().WithMessage("نوع الدم مطلوب.")
                .MaximumLength(50).WithMessage("اسم الشخص لا يجب أن يتجاوز 50 حرف.");

            RuleFor(x => x.PatientCode)
                .NotEmpty().WithMessage("كود المريض مطلوب.")
                .MaximumLength(25).WithMessage("كود المريض لا يجب أن يتجاوز 25 حرف.");
                
            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("تاريخ الإنشاء يجب أن يكون في الماضي أو الآن.");

            // إذا تحتاج فالديشن للطلبات
            // RuleForEach(x => x.OrdersAnalacyces).SetValidator(new OrdersAnalacycesValidator());
        }
    }
}
