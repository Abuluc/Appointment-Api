using AppointmentApi.DTOs.Users;

namespace AppointmentApi.Services
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<string?> UpdateUserRoleAsync(int userId, string newRole, int currentAdminId);
    }
}
