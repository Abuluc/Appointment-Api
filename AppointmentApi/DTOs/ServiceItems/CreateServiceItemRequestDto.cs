namespace AppointmentApi.DTOs.ServiceItems
{
    public class CreateServiceItemRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
