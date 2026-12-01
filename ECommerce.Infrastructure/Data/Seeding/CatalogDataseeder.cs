using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;

namespace ECommerce.Infrastructure.Data.Seeding
{
    public class CatalogDataseeder(StoreDbContext dbContext) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var PendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if(PendingMigrations.Any())
                {
                    await dbContext.Database.MigrateAsync(ct);
                }
                var seedRootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRootPath, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRootPath, "types.json", ct);
                await SeedIfEmptyAsync<Products, int>(seedRootPath, "products.json", ct);
                await SeedIfEmptyAsync<DeliveryMethod, int>(seedRootPath, "delivery.json", ct);

                var result = await dbContext.SaveChangesAsync(ct);

                if(result > 0 )
                    Console.WriteLine("Data Seeding successfully");
                else
                    Console.WriteLine("Faild To Seed Data......!");

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        private async Task SeedIfEmptyAsync<T , TKey>(string rootPath , string fileName , CancellationToken ct) where T : BaseEntity<TKey>
        {

            if (await dbContext.Set<T>().AnyAsync())
            {
                Console.WriteLine("Seeding.......Data Exists in The Table");
                return;

            }

            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
                return;

            using var fileStream = File.OpenRead(filePath);

            //json ====> List

            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream);

            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items); 


        }

    }
}
