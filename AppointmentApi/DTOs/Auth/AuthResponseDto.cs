namespace AppointmentApi.DTOs.Auth
{
    public class AuthResponseDto
    {
        required public string Token { get; set; }
        required public string Email { get; set; }
        required public string FullName { get; set; }
        required public string Role { get; set; }
    }
}
