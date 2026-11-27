using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Baskets;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace ECommerce.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        //Redis Connection ==> Download StackExchange.Redis NuGet Package

            private readonly StackExchange.Redis.IDatabase database;
            public BasketRepository(IConnectionMultiplexer connection) //  لازم اعرف الابليكشن ان فيه كونكشن جديد عشان اقدر استخدمه
            {
                database = connection.GetDatabase();
            }


        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timetoLive = default, CancellationToken ct = default)
        {
            var value = JsonSerializer.Serialize(basket);
            var result = await database.StringSetAsync(basket.Id, value, timetoLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;

        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            return await database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await database.StringGetAsync(basketId);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }
    }
}
