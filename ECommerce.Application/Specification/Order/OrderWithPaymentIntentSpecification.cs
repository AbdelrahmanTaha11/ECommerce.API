using ECommerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification.Order
{
    public class OrderWithPaymentIntentSpecification : BaseSpecification<Domain.Entities.Orders.Order, Guid>
    {
        public OrderWithPaymentIntentSpecification(string paymentIntentId):base(o => o.PaymentIntntId == paymentIntentId)
        {
            
        }

    }
}
