
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class SubOrderAnalayzePatientDtoValidator : AbstractValidator<SubOrderAnalayzePatientDtos>
    {
        public SubOrderAnalayzePatientDtoValidator()
        {
            RuleFor(x => x.OrderID)
                .NotEmpty().WithMessage("Order ID is required.")
                .GreaterThan(0).WithMessage("Order ID must be greater than 0.");

            RuleFor(x => x.analycesPatients)
                .NotNull().WithMessage("Analyze patient details are required.")
                .SetValidator(new AnalzePatientDtoValidator());
        }
    }
}
