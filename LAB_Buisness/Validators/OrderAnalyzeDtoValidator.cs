using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class OrderAnalyzeDtoValidator : AbstractValidator<OrderAnalyzeDto>
    {
        public OrderAnalyzeDtoValidator()
        {
       
        // PatientID يجب أن يكون معرفًا صحيحًا (أكبر من صفر)
        RuleFor(x => x.PatientID)
                .GreaterThan(0)
                .WithMessage("يجب إدخال رقم المريض بشكل صحيح.");

            // DoctorID حقل اختياري، وإذا أُدخل يجب أن يكون رقم موجب
            RuleFor(x => x.DoctorID)
                .Must(id => !id.HasValue || id > 0)
                .WithMessage("معرف الطبيب يجب أن يكون أكبر من صفر إذا تم إدخاله.");

            // CreateAt يجب أن لا يكون في المستقبل
            RuleFor(x => x.CreateAt)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("تاريخ الإنشاء يجب أن يكون في الحاضر أو الماضي.");

            // note: يمكن أن يكون فارغ أو أقصى طول 500 حرف مثلاً
            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("الملاحظة يجب ألا تتجاوز 500 حرف.");

            RuleFor(x => x.OrderStatus)
                .Must(val => val >= 0 && val <= 5)
                .WithMessage("حالة الطلب يجب أن تكون بين 0 و 5.");


            // UserID: اختياري، وإذا أُدخل يجب أن لا يتجاوز 200 حرف
            RuleFor(x => x.UserID)
                .MaximumLength(200)
                .WithMessage("معرف المستخدم يجب ألا يتجاوز 200 حرف.");
        }
    }
}
