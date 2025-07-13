using FluentValidation;
using LAB_Buisness.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Validators
{
    public  class SpeacizesValidator : AbstractValidator<SpeciliazeesDtos>
    {
        public SpeacizesValidator() 
        {

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("اسم التخصص مطلوب.")
                .MaximumLength(50).WithMessage("اسم التخصص يجب أن لا يتجاوز 50 حرف.");
            
        }
    }
}
