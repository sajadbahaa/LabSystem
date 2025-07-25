using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class ResultsValidator : AbstractValidator<ResultsDto>
    {
        public ResultsValidator()
        {

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("التاريخ مطلوب.");

            RuleFor(x => x.AnalysisResult)
               .NotEmpty().WithMessage("نتيجة التحليل مطلوبة.")
               .MaximumLength(50).WithMessage("نتيجة التحليل يجب أن لا تتجاوز 50 حرفًا.");


            RuleFor(x => x.Note).Length(0, 250)
                .WithMessage("الملاحظة يجب أن لا تتجاوز 250 حرفًا.")
               .MaximumLength(50).WithMessage("نتيجة التحليل يجب أن لا تتجاوز 250 حرفًا.");
        }
    }
}
