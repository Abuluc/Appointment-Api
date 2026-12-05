using AppointmentApi.DTOs.ServiceItems;
using AppointmentApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.AccessControl;

namespace AppointmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController :ControllerBase
    {
       private readonly IServiceItemService _serviceItemService;
        private readonly IValidator<CreateServiceItemRequestDto> _validator;
        public ServicesController(IServiceItemService serviceItemService, IValidator<CreateServiceItemRequestDto> validator)
        {
            _serviceItemService = serviceItemService;
            _validator = validator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllActive()
        {
            var activeServices = await _serviceItemService.GetAllActiveAsync();
            return Ok(activeServices);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceItemRequestDto createRequest)
        {
            var validationResult = await _validator.ValidateAsync(createRequest);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var createdService = await _serviceItemService.CreateAsync(createRequest);
            if (createdService == null)
            {
                return BadRequest(new { message = "Failed to create service item." });
            }
            return CreatedAtAction(nameof(GetAllActive), new { id = createdService.Id }, createdService);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _serviceItemService.SoftDeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Service item not found." });
            }
            return NoContent();
        }
    }
}
