using AppointmentApi.Data;
using AppointmentApi.DTOs.ServiceItems;
using Microsoft.EntityFrameworkCore;
namespace AppointmentApi.Services
{
    public class ServiceItemService : IServiceItemService
    {
      
        private readonly AppDbContext _context;
        public ServiceItemService(IConfiguration configuration, AppDbContext context)
        {
      
            _context = context;
        }
        public async Task<ServiceItemResponseDto> CreateAsync(CreateServiceItemRequestDto createRequest)
        {
            var newServiceItem = new Entities.ServiceItem
            {
                Name = createRequest.Name,
                Price = createRequest.Price,
                DurationMinutes = createRequest.DurationMinutes,
                IsActive = true // New service items are active by default
            };
            _context.ServiceItems.Add(newServiceItem);
            await _context.SaveChangesAsync();

            return new ServiceItemResponseDto
            {
                Id = newServiceItem.Id,
                Name = newServiceItem.Name,
                Price = newServiceItem.Price,
                DurationMinutes = newServiceItem.DurationMinutes,
                IsActive = newServiceItem.IsActive
            };
          
        }

        public async Task<List<ServiceItemResponseDto>> GetAllActiveAsync()
        {
            var activeServiceItems = _context.ServiceItems.AsNoTracking()
                .Where(si => si.IsActive)
                .Select(si => new ServiceItemResponseDto
                {
                    Id = si.Id,
                    Name = si.Name,
                    DurationMinutes = si.DurationMinutes,
                    Price = si.Price,
                    IsActive = si.IsActive
                }).ToListAsync();
                
            return await activeServiceItems;
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var serviceItem = await _context.ServiceItems.FindAsync(id);
            if (serviceItem == null || !serviceItem.IsActive)
            {
                return false;
            }

            serviceItem.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
