using FluentValidation;
using LAB_Buisness.Auth.Model;

namespace LAB_Buisness.Validators
{
    public class RegisterModelValidator : AbstractValidator<RegisterModel>
    {
        public RegisterModelValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("الاسم الكامل مطلوب")
                .MinimumLength(3).WithMessage("الاسم الكامل يجب أن يكون 3 أحرف على الأقل");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب")
                .MinimumLength(4).WithMessage("اسم المستخدم يجب أن يكون 4 أحرف على الأقل")
                .MaximumLength(30).WithMessage("اسم المستخدم طويل جدًا");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة")
                .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون 6 أحرف على الأقل")
                .Matches(@"[A-Z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل")
                .Matches(@"[a-z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل")
                .Matches(@"[0-9]").WithMessage("كلمة المرور يجب أن تحتوي على رقم واحد على الأقل");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches(@"^\d{11,15}$").WithMessage("رقم الهاتف يجب أن يكون أرقام فقط بين 10 إلى 15 رقم");
        }
    }

}
