using AppointmentApi.DTOs.Auth;

namespace AppointmentApi.Services.Auth
{
    public interface IAuthService
    {
         Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto registerRequest);
         Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginRequest);
    }
}
