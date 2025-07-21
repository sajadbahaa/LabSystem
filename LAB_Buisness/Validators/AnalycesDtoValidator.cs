using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class AnalycesDtoValidator : AbstractValidator<AnalycesDto>
    {
        public AnalycesDtoValidator()
        {
            RuleFor(x => x.CategoryID)
                .NotEmpty().WithMessage("اسم القسم مطلوب.");

            RuleFor(x => x.AnylysisName)
                .NotEmpty().WithMessage("اسم التحليل مطلوب.")
                .MaximumLength(50).WithMessage("اسم التحليل يجب أن لا يتجاوز 50 حرف.");

            RuleFor(x => x.Range)
               .NotEmpty().WithMessage("النسبة الطبيعية مطلوبة.")
               .MaximumLength(50).WithMessage("النسبة يجب أن لا يتجاوز 50 حرف.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).When(x => x.Price.HasValue)
                .WithMessage("السعر يجب أن يكون رقمًا غير سالب.");

            RuleFor(x => x.Duration)
                .GreaterThanOrEqualTo((short)0).When(x => x.Duration.HasValue)
                .WithMessage("المدة يجب أن تكون موجبة أو صفر.");

            RuleFor(x => x.UserID)
                .NotEmpty().WithMessage("معرف المستخدم مطلوب.");
        
        }
    }

}
