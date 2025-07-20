using FluentValidation;
using LAB_Buisness.DTOs.Auth;

namespace LAB_Buisness.Validators
{
    public class ResetPasswordModelValidator : AbstractValidator<ResetPasswordModel>
    {
        public ResetPasswordModelValidator()
        {
            RuleFor(x => x.UserName)
                 .NotEmpty().WithMessage("اسم المستخدم مطلوب")
                 .MinimumLength(4).WithMessage("اسم المستخدم يجب أن يكون 4 أحرف على الأقل")
                 .MaximumLength(30).WithMessage("اسم المستخدم طويل جدًا");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة")
                .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون 6 أحرف على الأقل")
                .Matches(@"[A-Z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير و صغير ورقم واحد على الأقل");
        }
    }
}
