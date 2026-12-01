using ECommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        private Order()
        {
            
        }

        public Order(string buyerEmail, OrderAddress shipToAddress, ICollection<OrderItem> items, int deliveryMethodId, decimal supTotal)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            Items = items;
            DeliveryMethodId = deliveryMethodId;
            SupTotal = supTotal;
        }

        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;

        public string BuyerEmail { get; set; } = default!;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];
        public int DeliveryMethodId { get; set; } // FK for DeliveryMethod
        public decimal SupTotal { get; set; } // Subtotal of the order before delivery and taxes
        //public decimal Total { get; set; } // Total of the order after delivery

        public decimal GetTotal()=> SupTotal + (DeliveryMethod?.Price ?? 0);
        

    }
}
