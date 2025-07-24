
//using FluentValidation;
//using LAB_Buisness.DTOs;

//namespace LAB_Buisness.Validators
//{
//    public class AppointmentDtoValidator : AbstractValidator<FindAppointmentDto>
//    {
//        public AppointmentDtoValidator()
//        {
//            //RuleFor(x => x.OrderID)
//            //    .NotEmpty().WithMessage("رقم الاوردو مطلوب.")
//            //    .GreaterThan(0).WithMessage("Order ID must be greater than 0.");

//            RuleFor(x => x.StartTime)
//                .NotEmpty().WithMessage("وقت البداية مطلوب.")
//                .LessThan(x => x.EndTime).WithMessage("وقت البداية يجب أن يكون قبل وقت النهاية.");

//            RuleFor(x => x.EndTime)
//                .NotEmpty().WithMessage("وقت النهاية مطلوب.")
//                .GreaterThan(x => x.StartTime).WithMessage("وقت النهاية يجب أن يكون بعد وقت البداية.");

//            RuleFor(x => x.Note)
//                .MaximumLength(250).WithMessage("الملاحظة يجب أن لا تتجاوز 250 حرف.")
//                .When(x => !string.IsNullOrEmpty(x.Note));
//        }
//    }
//}
