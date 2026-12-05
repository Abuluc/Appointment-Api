namespace AppointmentApi.DTOs.Users
{
    public class UserResponseDto
    {
        public required int Id { get; set; }
        public required string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }


    }
}
