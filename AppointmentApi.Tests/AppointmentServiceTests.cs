
using AppointmentApi.Data;
using AppointmentApi.DTOs.Appointments;
using AppointmentApi.Entities;
using AppointmentApi.Services;
using Microsoft.EntityFrameworkCore;

namespace AppointmentApi.Tests;

public class AppointmentServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task SeedServiceItemAsync(AppDbContext dbContext)
    {
        dbContext.ServiceItems.Add(new ServiceItem
        {
            Id = 1,
            Name = "Test Service",
            DurationMinutes = 60,
            IsActive = true
        });

        await dbContext.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAsync_WhenTimeOverlaps_ShouldReturnNull()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        await SeedServiceItemAsync(dbContext);

        var service = new AppointmentService(dbContext);
        var startTime = DateTime.UtcNow.AddDays(1);

        // Act
        var firstResult = await service.CreateAsync(
            1,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime
            });

        var secondResult = await service.CreateAsync(
            2,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime.AddMinutes(30)
            });

        // Assert
        Assert.NotNull(firstResult);
        Assert.Null(secondResult);
    }

    [Fact]
    public async Task CreateAsync_WhenPreviousAppointmentCancelled_ShouldCreateSuccessfully()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        await SeedServiceItemAsync(dbContext);

        var service = new AppointmentService(dbContext);
        var startTime = DateTime.UtcNow.AddDays(1);

        var firstResult = await service.CreateAsync(
            1,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime
            });

        Assert.NotNull(firstResult);

        // Act
        await service.CancelAsync(firstResult.Id, 1, "Customer");

        var secondResult = await service.CreateAsync(
            2,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime.AddMinutes(30)
            });

        // Assert
        Assert.NotNull(secondResult);
    }

    [Fact]
    public async Task CancelAsync_WhenAnotherCustomerTriesToCancel_ShouldReturnForbidden()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        await SeedServiceItemAsync(dbContext);

        var service = new AppointmentService(dbContext);
        var startTime = DateTime.UtcNow.AddDays(1);

        var appointment = await service.CreateAsync(
            1,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime
            });

        Assert.NotNull(appointment);

        // Act
        var result = await service.CancelAsync(
            appointment.Id,
            2,
            "Customer");

        // Assert
        Assert.Equal("Forbidden", result);
    }

    [Fact]
    public async Task CancelAsync_WhenAdminCancelsAnyAppointment_ShouldCancelSuccessfully()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        await SeedServiceItemAsync(dbContext);

        var service = new AppointmentService(dbContext);
        var startTime = DateTime.UtcNow.AddDays(1);

        var appointment = await service.CreateAsync(
            1,
            new CreateAppointmentRequestDto
            {
                ServiceItemId = 1,
                StartTime = startTime
            });

        Assert.NotNull(appointment);

        // Act
        var result = await service.CancelAsync(
            appointment.Id,
            2,
            "Admin");

        // Assert
        Assert.Null(result);
    }
}
