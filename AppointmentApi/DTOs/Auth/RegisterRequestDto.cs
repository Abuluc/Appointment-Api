namespace AppointmentApi.DTOs.Auth
{
    public class RegisterRequestDto
    {
        required public string FullName { get; set; }
        required public string Email { get; set; }
        required public string Password { get; set; }
    }
}
