
using FluentValidation;
using LAB_Buisness.DTOs;

namespace LAB_Buisness.Validators
{
    public class OrderResultAnalyzeDtoValidator : AbstractValidator<OrderResultAnalyzeDtos>
    {
        public OrderResultAnalyzeDtoValidator()
        {
            RuleFor(RuleFor => RuleFor.OrderID)
                .NotEmpty()
                .WithMessage("Order ID cannot be empty.");

            RuleFor(RuleFor => RuleFor.ResultAnalyzes)
                .NotEmpty()
                .WithMessage("Result analyzes cannot be empty.")
                .Must(resultAnalyzes => resultAnalyzes.Count > 0)
                .WithMessage("At least one result analyze must be provided.");
        }
    }
}
