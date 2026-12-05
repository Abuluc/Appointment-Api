namespace AppointmentApi.Entities
{
    public class ServiceItem
    {
        public int Id { get; set; }
        required public string Name { get; set; }
        public int DurationMinutes { get; set; }
        public decimal   Price { get; set; }
        public bool IsActive { get; set; } = true; // Default value is true 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); // Navigation property for the related Appointment
    }
}
