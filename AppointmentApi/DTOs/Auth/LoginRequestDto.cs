namespace AppointmentApi.DTOs.Auth
{
    public class LoginRequestDto
    {
        required public string Email { get; set; }
        required public string Password { get; set; }
    }
}
