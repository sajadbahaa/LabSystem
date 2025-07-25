
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DoctorsDtoValidator : AbstractValidator<DoctorsDto>
    {
        public DoctorsDtoValidator()
        {

            RuleFor(x => x.Name).NotEmpty().WithMessage("الاسم مطلوب.")
                .MaximumLength(100).WithMessage("الاسم يجب ألا يتجاوز 100 حرف.");

            RuleFor(x => x.CreateAt)
                .NotEmpty().WithMessage("تاريخ الإنشاء مطلوب.")
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("تاريخ الإنشاء يجب أن يكون في الماضي أو الحاضر.");

            RuleFor(x => x.SpecialzeID)
              .Must(id => !id.HasValue || id > 0)
              .WithMessage("معرف الاختصاص يجب أن يكون أكبر من صفر إذا تم إدخاله.");

            RuleFor(x => x.SenderID)
                 .Must(id => !id.HasValue || id > 0)
              .WithMessage("معرف الجهة المرسلة يجب أن يكون أكبر من صفر إذا تم إدخاله.");

            RuleFor(x => x.UserId)
              .NotEmpty().WithMessage("معرف المستخدم مطلوب.")
              .MaximumLength(300).WithMessage("معرف المستخدم لا يجب أن يتجاوز 300 حرفاً.");
        }
    }

}