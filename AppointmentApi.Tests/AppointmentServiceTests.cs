using AppointmentApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AppointmentApi.Entities;
using AppointmentApi.DTOs.Appointments;
using AppointmentApi.Services;


namespace AppointmentApi.Tests;

public class AppointmentServiceTests
{
    
    [Fact]
    public async Task CreateAsync_WhenTimeOverlaps_ShouldReturnNull()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var dbContext = new AppDbContext(options);

        dbContext.ServiceItems.Add(new ServiceItem { Id = 1, Name = "Test Service", DurationMinutes = 60, IsActive = true });
        await dbContext.SaveChangesAsync();
        var service = new AppointmentService(dbContext);
        var startTime = DateTime.UtcNow.AddDays(1);
        var firstResult = await service.CreateAsync(1, new CreateAppointmentRequestDto { ServiceItemId = 1, StartTime = startTime });
        var secondResult = await service.CreateAsync(2, new CreateAppointmentRequestDto { ServiceItemId = 1, StartTime = startTime.AddMinutes(30) });

        Assert.NotNull(firstResult);
        Assert.Null(secondResult);
    }
}
