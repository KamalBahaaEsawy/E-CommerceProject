using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IUnitOfWork 
    {
        IGenericRebository<T, Tkey> genericRebository<T, Tkey> () where T : BaseEntity<Tkey>;
        Task<int> SaveChngesAysnc();
    }
}
