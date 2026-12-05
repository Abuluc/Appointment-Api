namespace AppointmentApi.Entities
{

    public class Appointment
    {
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ServiceItemId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = "Pending"; // Default status is "Pending"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User User { get; set; } = null!;// Navigation property for the related User
    public ServiceItem ServiceItem { get; set; } = null!; // Navigation property for the related ServiceItem
    }
}
