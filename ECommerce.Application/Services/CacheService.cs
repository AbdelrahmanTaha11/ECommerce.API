using ECommerce.Application.Contracts;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class CacheService : ICacheService
    {
        private readonly ICacheRepository cacheRepository;

        public CacheService(ICacheRepository cacheRepository )
        {
            this.cacheRepository = cacheRepository;
        }

        public async Task<string?> GetDateAsync(string cacheKey)
        => await cacheRepository.GetAsync(cacheKey); 

       

        public async Task SetDataAsync(string cacheKey, object casheValue, TimeSpan? TimeToLive = null)
        {
            var jsonValue = JsonSerializer.Serialize(casheValue ,new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase

            });
            await cacheRepository.SetAsync(cacheKey, jsonValue, TimeToLive);
        }
    }
}
