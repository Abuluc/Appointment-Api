using FluentValidation;


namespace AppointmentApi.Validators
{
    public class RegisterRequestValidator : FluentValidation.AbstractValidator<DTOs.Auth.RegisterRequestDto>
    {
        public RegisterRequestValidator()
        {
          RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("FullName is required.")
                .MinimumLength(2).WithMessage("FullName must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("FullName cannot exceed 100 characters.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}   

            
