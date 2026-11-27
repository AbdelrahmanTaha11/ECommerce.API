using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.Baskets
{
    public class CustomerBasket
    {
        public string Id { get; set; } = default!; // Create From FrontEnd

        public ICollection<BasketItem> Items { get; set; } = [];

    }
}
