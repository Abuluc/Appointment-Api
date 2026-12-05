using AppointmentApi.DTOs.Users;
using AppointmentApi.Entities;
using AppointmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AppointmentApi.DTOs.Users;
namespace AppointmentApi.Controllers 
{

    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();
            if (users == null)
            {
                return NotFound(new { message = "Kullanıcı bulunamadı." });
            }
            return Ok(users);
        }
    [HttpPatch("{id}/role")]
    public async Task<IActionResult> UpdateUserRoleAsync(int id, [FromBody] UpdateUserRoleRequestDto request)
        {
            int currentAdminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _userService.UpdateUserRoleAsync(id, request.Role, currentAdminId);
         
                if (result == "SelfChangeNotAllowed")
                {
                    return BadRequest(new { message = "You cannot change your own role." });
                }
                else if (result == "NotFound")
                {
                    return NotFound(new { message = "User not found." });
                }
                else if (result == "InvalidRole")
                {
                    return BadRequest(new { message = "Invalid role." });
                }
            

            return Ok(new { message = "User role updated successfully." });
        }
    }
}
