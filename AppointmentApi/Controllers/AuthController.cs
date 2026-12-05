using AppointmentApi.DTOs.Auth;
using AppointmentApi.Services.Auth;
using AppointmentApi.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AppointmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IValidator<RegisterRequestDto> _validator;
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService, IValidator<RegisterRequestDto> validator)
        {
            _validator = validator;
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequest)
        {
            var validationResult = await _validator.ValidateAsync(registerRequest);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }
            var authResponse = await _authService.RegisterAsync(registerRequest);
            if (authResponse == null)
            {
                return Conflict(new { message = "Email already exists." });
            }
            return StatusCode(201, authResponse);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var authResponse = await _authService.LoginAsync(loginRequest);
            if (authResponse == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }
            return Ok(authResponse);
        }
    }
}
