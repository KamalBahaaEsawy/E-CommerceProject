using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRebository <T,Tkey> where T : BaseEntity<Tkey>
    {
        Task<IEnumerable<T>> GetAllAysnc();
        Task<IEnumerable<T>> GetAllAysnc(IBaseSpecifications<T,Tkey> specification);
        Task <T?> GetById (Tkey id);
        Task<T?> GetById(IBaseSpecifications<T,Tkey> specification);
        Task <int> GetCountAsync (IBaseSpecifications<T, Tkey> specification); 
        Task AddAysnc (T Entity);
        void Delete (T Entity);
        void Update (T Entity);

    }
}
