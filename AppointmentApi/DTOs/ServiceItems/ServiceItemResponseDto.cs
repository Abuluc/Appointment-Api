namespace AppointmentApi.DTOs.ServiceItems
{
    public class ServiceItemResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
