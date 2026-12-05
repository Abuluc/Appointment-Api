namespace AppointmentApi.DTOs.Appointments
{
    public class CreateAppointmentRequestDto
    {
        public int ServiceItemId { get; set; }
        public DateTime StartTime { get; set; }

    }
}
