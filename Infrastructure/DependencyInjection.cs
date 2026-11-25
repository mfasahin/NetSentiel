using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetSentiel.Application.Abstractions;
using NetSentiel.Infrastructure.Data;

namespace NetSentiel.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "appsettings.json içinde 'DefaultConnection' bağlantı dizesi bulunamadı.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // Application "IAppDbContext" isteyince AppDbContext verilsin
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        return services;
    }
}