using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class SenderDtoValidator : AbstractValidator<SendersDto>
    {
        public SenderDtoValidator()
        {
            RuleFor(x => x.SenderName).NotEmpty().WithMessage("الاسم مطلوب.")
                   .MaximumLength(100).WithMessage("الاسم لا يجب ان يتجاوز 100 حرف!.");



        }
    }
}
