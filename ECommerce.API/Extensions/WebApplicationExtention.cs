using ECommerce.Domain.Contracts;
using System.Diagnostics.Contracts;
using System.Security.Principal;

namespace ECommerce.API.Extensions
{
    public static class WebApplicationExtention
    {
        public static async Task<WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var Seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            var identity = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await Seeder.SeedDataAsync();
            await identity.SeedDataAsync();
            return app;
        }

    }
}
