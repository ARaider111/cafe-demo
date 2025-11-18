using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace cafe_demo.Data;

public class CafeDbContextFactory : IDesignTimeDbContextFactory<CafeDbContext>
{
    public CafeDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CafeDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=cafe;Username=postgres;Password=70esadel");

        return new CafeDbContext(optionsBuilder.Options);
    }
}
