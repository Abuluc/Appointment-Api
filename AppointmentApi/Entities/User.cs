namespace AppointmentApi.Entities
{
    public class User
    {
        public int Id { get; set; }
        required public string FullName { get; set; }
        required public string Email { get; set; }
        required public string PasswordHash { get; set; }
        public string Role { get; set; } = "Customer"; // Default role is "Customer"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); // Navigation property for the related Appointment
    }
}
