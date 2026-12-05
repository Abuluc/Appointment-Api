using AppointmentApi.DTOs.ServiceItems;

namespace AppointmentApi.Services
{
    public interface IServiceItemService
    {
        Task<List<ServiceItemResponseDto>> GetAllActiveAsync();
        Task<ServiceItemResponseDto?> CreateAsync(CreateServiceItemRequestDto createRequest);
        Task<bool> SoftDeleteAsync(int id);
    }
}
