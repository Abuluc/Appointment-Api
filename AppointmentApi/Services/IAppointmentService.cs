using AppointmentApi.DTOs.Appointments;

namespace AppointmentApi.Services
{
    public interface IAppointmentService
    {
        Task<AppointmentResponseDto?> CreateAsync(int userId,CreateAppointmentRequestDto request);
        Task<List<AppointmentResponseDto>> GetMyAppointmentsAsync(int userId,string? status,int page,int pageSize);
        Task<string?> CancelAsync(int appointmentId,int userId,string userRole);
      
    }
}
