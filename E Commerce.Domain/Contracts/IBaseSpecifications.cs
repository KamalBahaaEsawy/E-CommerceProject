using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IBaseSpecifications <Tentity ,Tkey> where Tentity : BaseEntity<Tkey>
    {
        public ICollection<Expression<Func<Tentity, object>>> IncludeExpressions { get; }
        public Expression<Func<Tentity,bool>> Criteria { get; }

        public Expression<Func<Tentity, object>>? orderbyasc { get; }
        public Expression<Func<Tentity,object>>? orderbydesc { get; }
        public int Skip {  get;}
        public int Take { get; }
        public bool IsaPagendated { get; }
    }
}
