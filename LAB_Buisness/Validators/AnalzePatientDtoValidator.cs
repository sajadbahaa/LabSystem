
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class AnalzePatientDtoValidator : AbstractValidator<AnalzePatientDtos>
    {
        public AnalzePatientDtoValidator()
        {
            RuleFor(x => x.AnaliyseID)
                .GreaterThan(0)
                .WithMessage("يجب إدخال رقم التحليل (AnaliyseID) بشكل صحيح.");
        }
    }
}
