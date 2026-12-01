using ECommerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Oeders
{
    public class OrderToReturnDto
    {
        public Guid Id { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public string DeliveryMethod { get; set; } = default!;
        public decimal DeliveryMethodCost { get; set; } 

        public OrderStatus Status { get; set; } = default!;
        public decimal Total { get; set; } 
        public decimal SupTotal { get; set; }

        public ICollection<OrderItemDto> Items { get; set; }




    }
}
