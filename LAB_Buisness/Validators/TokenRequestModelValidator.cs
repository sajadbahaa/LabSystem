
using FluentValidation;
using LAB_Buisness.Auth.Model;

namespace LAB_Buisness.Validators
{
    public class TokenRequestModelValidator : AbstractValidator<TokenRequestModel>
    {
        public TokenRequestModelValidator()
        {
            RuleFor(RuleFor => RuleFor.UserName)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
                .MinimumLength(3).WithMessage("اسم المستخدم يجب أن يكون على الأقل 3 أحرف.");

            RuleFor(RuleFor => RuleFor.Password)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة.")
                .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون على الأقل 6 أحرف.");
        }
    }
}
