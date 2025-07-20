
using FluentValidation;
using LAB_Buisness.DTOs.Auth;

namespace LAB_Buisness.Validators
{
    public class RoleModelValidtor : AbstractValidator<RoleModel>
    {
        public RoleModelValidtor()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("ايدي اليوز مطلوب.")
                .MaximumLength(250).WithMessage("ايدي اليوزر يجب أن لا يتجاوز 250 حرف.");
            RuleFor(x => x.RoleName).NotEmpty()
                .MaximumLength(50).WithMessage("اسم الدور يجب أن لا يتجاوز 50 حرف.");
        }
    }
}
