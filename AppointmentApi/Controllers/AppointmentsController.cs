using AppointmentApi.DTOs.Appointments;
using AppointmentApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace AppointmentApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreateAppointmentRequestDto> _validator;

        public AppointmentsController(IAppointmentService appointmentService, IValidator<CreateAppointmentRequestDto> validator)
        {
            _appointmentService = appointmentService;
            _validator = validator;
        } 

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateAppointmentRequestDto request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _appointmentService.CreateAsync(userId, request);
            if (result == null)
            {
                return Conflict(new { message = "Selected time slot is already booked." });
            }
            return StatusCode(201, result);
        }
        [HttpGet("my")]
        public async Task<IActionResult> GetMyAppointmentsAsync([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var appointments = await _appointmentService.GetMyAppointmentsAsync(userId, status, page, pageSize);
            return Ok(appointments);
        }
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelAppointmentAsync(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userRole = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var result = await _appointmentService.CancelAsync(id, userId, userRole);
            if (result == "NotFound")
            {
                return NotFound(new { message = "Appointment not found." });
            }
            else if (result == "Forbidden")
            {
                return StatusCode(403, new { message = "You are not authorized to cancel this appointment." });
            }
            else if (result == "AlreadyCancelled")
            {
                return BadRequest(new { message = "Appointment is already cancelled." });
            }
            return Ok(new { message = "Appointment cancelled successfully." });
        }
    }
}
