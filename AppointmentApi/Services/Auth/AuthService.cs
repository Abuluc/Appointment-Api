using AppointmentApi.Data;
using AppointmentApi.DTOs.Auth;
using AppointmentApi.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using AppointmentApi.Services.Auth;
namespace AppointmentApi.Services
{
    
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        public AuthService(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto registerRequest)
        {
            var normalizedEmail = registerRequest.Email.Trim().ToLowerInvariant();
            // Check if the email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
            if (existingUser != null)
            {
                return null; // Email already exists
            }
            // Create a new user
            var newUser = new User
            {
                FullName = registerRequest.FullName,
                Email = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
                Role = "Customer" // Default role
            };
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            // Generate JWT token
            var token = GenerateJwtToken(newUser);
            return new AuthResponseDto
            {
                Token = token,
                Email = newUser.Email,
                FullName = newUser.FullName,
                Role = newUser.Role
            };
        }
        public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginRequest)
        {
            var normalizedEmail = loginRequest.Email.Trim().ToLowerInvariant();
            // Check if the user exists
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
            {
                return null; // Invalid email or password
            }
            // Generate JWT token
            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role
            };
        }
        private string GenerateJwtToken(User user)
        {
           
            var issuer = _configuration.GetSection("Jwt:Issuer").Value;
            var audience = _configuration.GetSection("Jwt:Audience").Value;
            var expirationInMinutes = int.Parse(_configuration.GetSection("Jwt:ExpirationInMinutes").Value);
            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, user.Email),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
            };
            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(expirationInMinutes),
                signingCredentials: credentials
            );
            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }
      }
}
