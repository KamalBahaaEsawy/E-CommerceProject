using E_Commerce.Domain;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence
{
    public static class  SpecificationsEvaluator
    {
        public static IQueryable<Tentity> CreateQuery<Tentity, Tkey>(IQueryable<Tentity> entrypoint, IBaseSpecifications<Tentity, Tkey> specifications) where Tentity : BaseEntity<Tkey>
        {
            var query = entrypoint;
            if (specifications is not null)
            {
                if (specifications.Criteria is not null)
                {
                    query= query.Where(specifications.Criteria);
                }
                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                {
                    query = specifications.IncludeExpressions.Aggregate(query,
                        (current, include) => current.Include(include));
                }

                if (specifications.orderbyasc is not null)
                {
                    query.OrderBy(specifications.orderbyasc);
                }
                if (specifications.orderbydesc is not null)
                {
                    query.OrderByDescending(specifications.orderbydesc);
                }
               if (specifications.IsaPagendated)
                {
                    query = query.Take(specifications.Take).Skip(specifications.Skip);
                }
            }
            return query;
        }
    }
}



