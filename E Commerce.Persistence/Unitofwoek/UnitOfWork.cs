using E_Commerce.Domain;
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.Dbcontexts;
using E_Commerce.Persistence.Rebositores;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Unitofwoek
{
    public class UnitOfWork (StoreDbContext _Context) : IUnitOfWork
    {
        ConcurrentDictionary<string,object> _rebo = new ConcurrentDictionary<string,object>();
        public IGenericRebository<T, Tkey> genericRebository<T, Tkey>() where T : BaseEntity<Tkey>
        {
            return (IGenericRebository<T,Tkey>) _rebo.GetOrAdd(typeof(T).Name,new GenericRebository<T,Tkey>(_Context));
        }
        
        public async Task<int> SaveChngesAysnc()
        {
           return await _Context.SaveChangesAsync();
        }
    }
}
