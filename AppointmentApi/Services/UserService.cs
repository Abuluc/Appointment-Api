using AppointmentApi.Data;
using AppointmentApi.DTOs.Users;
using Microsoft.EntityFrameworkCore;

namespace AppointmentApi.Services
{
    public class UserService : IUserService 
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            return await _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).Select(s => new UserResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                Role = s.Role,
                CreatedAt = s.CreatedAt
            }).ToListAsync();
        }
        public async Task<string?> UpdateUserRoleAsync(int userId, string newRole, int currentAdminId)
        {

            if (newRole == "Admin" || newRole == "Customer")
            {
                if (userId == currentAdminId)
                {
                    return "SelfChangeNotAllowed";
                }
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.Role = newRole;
                    await _context.SaveChangesAsync();
                    return null;
                }
                else
                {
                    return "NotFound";
                }
            }
            else
            {
                return "InvalidRole";
            }
            
        }
    }
}
