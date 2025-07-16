
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class SenderDtoValidator : AbstractValidator<FindSenderDto>
    {
        public SenderDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("الاسم مطلوب.")
                   .MaximumLength(100).WithMessage("الاسم لا يجب ان يتجاوز 100 حرف!.");

            RuleFor(x => x.Description).MaximumLength(500).WithMessage("الوصف لا يجب ان يتجاوز 500 حرف!");
        }
    }
}
