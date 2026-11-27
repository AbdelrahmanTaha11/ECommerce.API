using ECommerce.Domain.Common;
using ECommerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Specification
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecification<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
                                                                    //الترتيب هنا بيفرق
                                                                    //Where 1
                                                                    //Include 2
              if(spec.Criteria != null)
              {
                query = query.Where(spec.Criteria);
              }

              if (spec.IncludeExpressions.Any())
              {
                    foreach (var expression in spec.IncludeExpressions)
                    {
                        query = query.Include(expression);
                    }
              }

              if(spec.OrderBy != null)
              {
                query = query.OrderBy(spec.OrderBy);
              }

              if(spec.OrderByDescending != null)
              {
                query = query.OrderByDescending(spec.OrderByDescending);
              }

            if (spec.IsPaginated)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);

            }

            return query;
        }   


    }
}
