
using FluentValidation;
using LAB_Buisness.Auth.Model;

namespace LAB_Buisness.Validators
{
    public class ChangePasswordModelValidator : AbstractValidator<ChangePasswordModel>
    {
        public ChangePasswordModelValidator()
        {
            RuleFor(x => x.UserName)
                 .NotEmpty().WithMessage("اسم المستخدم مطلوب")
                 .MinimumLength(4).WithMessage("اسم المستخدم يجب أن يكون 4 أحرف على الأقل")
                 .MaximumLength(30).WithMessage("اسم المستخدم طويل جدًا");

            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("كلمة المرور القديمة مطلوبة")
                .Length(6, 100).WithMessage("كلمة المرور يجب أن تكون 6 أحرف على الأقل");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة")
                .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون 6 أحرف على الأقل")
                .Matches(@"[A-Z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير و صغير ورقم واحد على الأقل");
        }
    }
}
