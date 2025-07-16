using FluentValidation;
using LAB_Buisness.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Validators
{
    public  class CategoriesValidator : AbstractValidator<FindCategoriesDtos>
    {
        public CategoriesValidator() 
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("اسم القسم مطلوب.")
                .MaximumLength(50).WithMessage("اسم القسم يجب أن لا يتجاوز 60 حرف.");




        }
    }
}
