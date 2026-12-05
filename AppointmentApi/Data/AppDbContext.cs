
using AppointmentApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentApi.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        modelBuilder.Entity<ServiceItem>()
            .Property(s => s.Price) 
            .HasPrecision(18, 2);

        // Configure the relationships between entities
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User)
            .WithMany(u => u.Appointments)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.ServiceItem)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<ServiceItem> ServiceItems { get; set; }
}
