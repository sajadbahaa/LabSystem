using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class PeopleDtoValidatior : AbstractValidator<PeopleDto>
    {
        public PeopleDtoValidatior()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
                .MaximumLength(100).WithMessage("اسم المستخدم يجب ألا يتجاوز 100 حرف.");

            RuleFor(x => x.Age)
                .NotNull().WithMessage("العمر مطلوب.")
                .InclusiveBetween((byte)0, (byte)120).WithMessage("العمر يجب أن يكون بين 1 و 120 سنة.");

            RuleFor(x => x.gender)
                .NotNull().WithMessage("الجنس مطلوب.")
                .Must(g => g == 1 || g == 2).WithMessage("الجنس يجب أن يكون 1 (ذكر) أو 2 (أنثى).");

            RuleFor(x => x.Phone)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().When(x => !string.IsNullOrWhiteSpace(x.Phone)).WithMessage("رقم الهاتف لا يمكن أن يكون فارغًا.")
                .Matches(@"^\d{10,15}$").When(x => !string.IsNullOrWhiteSpace(x.Phone))
                .WithMessage("رقم الهاتف يجب أن يحتوي فقط على أرقام، وطوله بين 10 إلى 15 رقم.");
        }
    }
}
