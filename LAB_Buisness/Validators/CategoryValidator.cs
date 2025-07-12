using FluentValidation;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Validators
{
    public class CategoryValidator : AbstractValidator<Categories>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("اسم الفئة مطلوب.")
                .MaximumLength(60).WithMessage("اسم الفئة يجب ألا يتجاوز 60 حرف.");
        }
    }
}
