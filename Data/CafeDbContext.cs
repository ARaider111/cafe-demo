using cafe_demo.Models;
using Microsoft.EntityFrameworkCore;

namespace cafe_demo.Data;

public class CafeDbContext : DbContext
{
    public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
    { }

    public DbSet<User> Users { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<ShiftUser> ShiftsUsers { get; set; }
    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Регистрируем enum в схеме public
        modelBuilder.HasPostgresEnum<Roles>("public", "roles");

        // Указываем тип поля полностью: public.roles
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasColumnType("public.roles");

        base.OnModelCreating(modelBuilder);
    }
}