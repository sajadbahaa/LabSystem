using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators;

public class ActivityLogsDtoValidator : AbstractValidator<ActivityLogsDto>
{
    public ActivityLogsDtoValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
            .MaximumLength(100).WithMessage("اسم المستخدم يجب ألا يتجاوز 100 حرف.");

        RuleFor(x => x.Department).NotEmpty().WithMessage("القسم مطلوب.")
            .MaximumLength(100).WithMessage("اسم القسم يجب ألا يتجاوز 100 حرف.");
           
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("الوصف مطلوب.")
            .MaximumLength(500).WithMessage("الوصف يجب ألا يتجاوز 500 حرف.");

        RuleFor(x => x.EventDate)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("تاريخ الحدث لا يمكن أن يكون في المستقبل.");
        
        RuleFor(x => x.DeviceInfo)
            .MaximumLength(255).WithMessage("معلومات الجهاز يجب ألا تتجاوز 255 حرف.")
            .When(x => !string.IsNullOrEmpty(x.DeviceInfo));
    }
}
