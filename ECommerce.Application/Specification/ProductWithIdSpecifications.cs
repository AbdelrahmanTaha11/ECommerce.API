using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification
{
    public class ProductWithIdSpecifications : BaseSpecification<Products , int>
    {
        public ProductWithIdSpecifications(HashSet<int> productId) : base(p=>productId.Contains(p.Id))  
        {
            
        }

    }
}
