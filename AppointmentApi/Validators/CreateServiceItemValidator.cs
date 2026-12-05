using FluentValidation;

namespace AppointmentApi.Validators
{
    public class CreateServiceItemValidator : FluentValidation.AbstractValidator<DTOs.ServiceItems.CreateServiceItemRequestDto>
    {
        public CreateServiceItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.").MinimumLength(2).WithMessage("Name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(x => x.DurationMinutes)
                .GreaterThanOrEqualTo(15).WithMessage("Duration must be greater than 15.").LessThanOrEqualTo(480).WithMessage("Duration cannot exceed 480 minutes.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");
        }
    
    }
}
