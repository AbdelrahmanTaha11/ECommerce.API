using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDateAsync(string cacheKey);
        Task SetDataAsync(string cacheKey, object casheValue, TimeSpan? TimeToLive = default);



    }
}
