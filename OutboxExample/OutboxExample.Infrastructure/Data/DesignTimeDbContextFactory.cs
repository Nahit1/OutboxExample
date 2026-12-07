using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OutboxExample.Infrastructure.Data;

// Sadece "dotnet ef" komutlari icin. Uygulama calisirken kullanilmaz.
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=outbox_example;Username=outbox;Password=outbox")
            .Options;

        return new AppDbContext(options);
    }
}
