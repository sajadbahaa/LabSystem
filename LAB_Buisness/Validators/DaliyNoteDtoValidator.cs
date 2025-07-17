
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DaliyNoteDtoValidator : AbstractValidator<FindDaliyNoteDto>
    {
        public DaliyNoteDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("العنوان مطلوب.")
                .MaximumLength(80).WithMessage("العنوان لا يجب ان يتجاوز 80 حرف.");

            RuleFor(x => x.Description).NotEmpty().WithMessage("الوصف مطلوب.")
                .MaximumLength(250).WithMessage("الوصف لا يجب ان يتجاوز 500 حرف.");

            RuleFor(x => x.UserID)
                .NotEmpty().WithMessage("المستخدم مطلوب.")
                .MaximumLength(250).WithMessage("المستخدم لا يجب ان يتجاوز 250 حرف.");
        }
    }
}
