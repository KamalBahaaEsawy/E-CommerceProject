using E_Commerce.Domain;
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Rebositores
{
    public class GenericRebository<T, Tkey>(StoreDbContext _dbContext) : IGenericRebository<T, Tkey> where T : BaseEntity<Tkey>
    {
        public async Task AddAysnc(T Entity)
        {
            await _dbContext.Set<T>().AddAsync(Entity);
        }

        public void Delete(T Entity)
        {
            _dbContext.Set<T>().Remove(Entity);
        }

        public async Task<IEnumerable<T>> GetAllAysnc()
        {
            return await _dbContext.Set<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllAysnc(IBaseSpecifications<T, Tkey> specification)
        {
          return  await SpecificationsEvaluator.CreateQuery(_dbContext.Set<T>(), specification).ToListAsync ();
        }

        public async Task<T?> GetById(Tkey id)
        {
           return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<T?> GetById(IBaseSpecifications<T, Tkey> specification)
        {
          return await SpecificationsEvaluator.CreateQuery(_dbContext.Set<T>(), specification).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountAsync(IBaseSpecifications<T, Tkey> specification)
        {
            return await SpecificationsEvaluator.CreateQuery(_dbContext.Set<T>(),specification).CountAsync();
        }

        public void Update(T Entity)
        {
            _dbContext.Update(Entity);
        }
    }
}
