using ECommerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification.Order
{
    public class OrderSpecification : BaseSpecification<Domain.Entities.Orders.Order, Guid>
    {
        public OrderSpecification(string email)
            : base(o => o.BuyerEmail == email)
        {
            AddInclude(o => o.DeliveryMethod);
            AddInclude(o => o.Items);
            AddOrderByDescending(x=>x.OrderDate);
        }
        public OrderSpecification(Guid id, string email)
            : base(o => o.Id == id && o.BuyerEmail == email)
        {
            AddInclude(o => o.Items);
            AddInclude(o => o.DeliveryMethod);
            
        }
    }
}