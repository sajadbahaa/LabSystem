
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class PatientDtoValidator : AbstractValidator<PatientDto>
    {
        public PatientDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("الاسم مطلوب.")
                .MaximumLength(100).WithMessage("الاسم لا يجب أن يتجاوز 100 حرف.");

            RuleFor(x => x.Age)
                .InclusiveBetween((byte)0, (byte)120)
                .WithMessage("العمر يجب أن يكون بين 0 و 120.");
         
            RuleFor(x => x.Phone).MaximumLength(12)
                .When(x => !string.IsNullOrWhiteSpace(x.Phone))
                .WithMessage("رقم الهاتف لا يجب أن يتجاوز 12 حرف.");

            RuleFor(x => x.CreatedAt)
                 .Must(date => date != default)
                 .WithMessage("التاريخ مطلوب.")
                 .LessThanOrEqualTo(DateTime.Now)
                 .WithMessage("لا يمكن اختيار تاريخ في المستقبل.");

            RuleFor(x => x.PatientCode)
                .NotEmpty().WithMessage("كود المريض مطلوب.")
                .MaximumLength(50).WithMessage("كود المريض لا يجب أن يتجاوز 50 حرفاً.");

            RuleFor(x => x.gender)
                .InclusiveBetween((byte)1, (byte)2)
                .WithMessage("الجنس يجب أن يكون 1 (ذكر) أو 2 (أنثى).");

            RuleFor(x => x.Notes)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Notes))
                .WithMessage("الملاحظات لا يجب أن تتجاوز 100 حرف.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("معرف المستخدم مطلوب.")
                .MaximumLength(300).WithMessage("معرف المستخدم لا يجب أن يتجاوز 300 حرفاً.");
        }
    }

}
