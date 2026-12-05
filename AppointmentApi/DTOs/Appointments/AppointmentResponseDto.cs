namespace AppointmentApi.DTOs.Appointments
{
    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public int ServiceItemId { get; set; }
        public string? ServiceName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
