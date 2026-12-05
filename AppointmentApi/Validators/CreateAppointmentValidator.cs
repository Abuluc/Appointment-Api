using AppointmentApi.DTOs.Appointments;
using FluentValidation;
using System.Data;

namespace AppointmentApi.Validators
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentRequestDto>

    {
        public CreateAppointmentValidator()
        {
            RuleFor(x => x.ServiceItemId)
           .GreaterThan(0).WithMessage("ServiceItemId must be greater than 0.");
            RuleFor(x => x.StartTime)
                .GreaterThan(_ => DateTime.UtcNow).WithMessage("StartTime must be in the future.");

        }
       
    }
}
