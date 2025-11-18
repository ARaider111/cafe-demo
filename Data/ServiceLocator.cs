namespace cafe_demo.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using cafe_demo.Data;

public static class ServiceLocator
{
    public static ServiceProvider Provider { get; private set; }

    static ServiceLocator()
    {
        var services = new ServiceCollection();

        services.AddDbContext<CafeDbContext>(options =>
            options.UseNpgsql("Host=localhost;Port=5432;Database=cafe;Username=postgres;Password=70esadel"));

        Provider = services.BuildServiceProvider();
    }

    public static T Get<T>() where T : notnull
        => Provider.GetRequiredService<T>();
}
