using AppointmentApi.Data;
using AppointmentApi.DTOs.Appointments;
using Microsoft.EntityFrameworkCore;

namespace AppointmentApi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;
        public AppointmentService(AppDbContext context)
        {

            _context = context;
        }

        public async Task<string?> CancelAsync(int appointmentId, int userId, string userRole)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId);
            if (appointment == null)
            {
                return "NotFound";
            }
            if (appointment.UserId != userId && userRole != "Admin")
            {
                return "Forbidden";
            }
            if (appointment.Status == "Cancelled")
            {
                return "AlreadyCancelled";
            }
            appointment.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<AppointmentResponseDto?> CreateAsync(int userId, CreateAppointmentRequestDto request)
        {
            var serviceItem = await _context.ServiceItems.FirstOrDefaultAsync(si => si.Id == request.ServiceItemId && si.IsActive);
            if (serviceItem == null || !serviceItem.IsActive)
            {
                throw new KeyNotFoundException("Service item not found or inactive.");
            }
            var endTime = request.StartTime.AddMinutes(serviceItem.DurationMinutes);
            var overlappingAppointment = await _context.Appointments
                .Where(a => a.Status != "Cancelled")
                .Where(a => (request.StartTime < a.EndTime && endTime > a.StartTime))
                .AnyAsync();
            if (overlappingAppointment)
            {
                return null;
            }
            var newAppointment = new Entities.Appointment
            {
                UserId = userId,
                ServiceItemId = request.ServiceItemId,
                StartTime = request.StartTime,
                EndTime = endTime,
                Status = "Pending" // Default status
            };
            _context.Appointments.Add(newAppointment);
            await _context.SaveChangesAsync();

            return new AppointmentResponseDto
            {
                Id = newAppointment.Id,
                ServiceName = serviceItem.Name,
                ServiceItemId = newAppointment.ServiceItemId,
                StartTime = newAppointment.StartTime,
                EndTime = newAppointment.EndTime,
                Status = newAppointment.Status,
                CreatedAt = newAppointment.CreatedAt
            };
        }

        public async Task<List<AppointmentResponseDto>> GetMyAppointmentsAsync(int userId, string? status, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 50);
            var query = _context.Appointments.AsNoTracking()
                .Where(a => a.UserId == userId);
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            return await query.OrderByDescending(a => a.StartTime).Skip((page - 1) * pageSize).Take(pageSize).Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                ServiceName = a.ServiceItem.Name,
                ServiceItemId = a.ServiceItemId,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            }).ToListAsync();
        }
    }
}
