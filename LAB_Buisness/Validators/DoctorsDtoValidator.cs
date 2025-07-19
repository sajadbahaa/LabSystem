
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class DoctorsDtoValidator : AbstractValidator<FindDoctorsDto>
    {
        public DoctorsDtoValidator()
        {

            //RuleFor(x => x.Name).NotEmpty().WithMessage("الاسم مطلوب.")
            //    .MaximumLength(100).WithMessage("الاسم يجب ألا يتجاوز 100 حرف.");

            //RuleFor(x => x.CreateAt)
            //    .NotEmpty().WithMessage("تاريخ الإنشاء مطلوب.")
            //    .LessThanOrEqualTo(DateTime.Now)
            //    .WithMessage("تاريخ الإنشاء يجب أن يكون في الماضي أو الحاضر.");

            //RuleFor(x => x.SpecialtiesName).MaximumLength(100)
            //    .When(x => !string.IsNullOrWhiteSpace(x.SpecialtiesName))
            //    .WithMessage("الاختصاص يجب ألا يتجاوز 100 حرف.");

            //RuleFor(x => x.Name).MaximumLength(100)
            //    .When(x => !string.IsNullOrWhiteSpace(x.SpecialtiesName))
            //    .WithMessage("اسم المُرسِل يجب ألا يتجاوز 100 حرف.");

            //RuleFor(x => x.UserId)
            //  .NotEmpty().WithMessage("معرف المستخدم مطلوب.")
            //  .MaximumLength(300).WithMessage("معرف المستخدم لا يجب أن يتجاوز 300 حرفاً.");
        }
    }

}