using E_Commerce.Domain;
using E_Commerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    public abstract class BaseSpecifications<Tentity, Tkey> : IBaseSpecifications<Tentity, Tkey> where Tentity : BaseEntity<Tkey>
    {

        public Expression<Func<Tentity, bool>> Criteria { get; }

        protected BaseSpecifications(Expression<Func<Tentity, bool>> _Criteria)
        {
            Criteria = _Criteria;
        }

       
        public ICollection<Expression<Func<Tentity, object>>> IncludeExpressions { get; } = [];

        protected void Addinclude(Expression<Func<Tentity, object>> expression)
        {
            IncludeExpressions.Add(expression);
        }

        public Expression<Func<Tentity, object>> ? orderbyasc { get; private set; }

        public Expression<Func<Tentity, object>> ? orderbydesc { get; private set; } 

        protected void addorderbyasc (Expression< Func<Tentity, object>> expression)
        {
            orderbyasc=expression;
        }

        protected void addorderbydecs (Expression< Func<Tentity, object>> expression)
        {
            orderbydesc=expression;
        }

        public int Skip { get; private set; } 
        public int Take { get; private set; }
        public bool IsaPagendated { get; private set; }
        
        protected void Pagenation (int PageSize , int PageIndex)
        {
            IsaPagendated= true;
            Skip =  PageSize *(PageIndex-1);
            Take = PageSize;
        }
    }

}
