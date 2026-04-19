using E_Commerce.Domain.Entites;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    public class ProductCountSpecification : BaseSpecifications<Product, int>
    {
       public ProductCountSpecification(ProductQueryParams productQuery) : base (p=>(!productQuery.BrandId.HasValue|| p.BrandtId==productQuery.BrandId)&& productQuery.TypeId.HasValue||p.Typeid==productQuery.TypeId
       &&string.IsNullOrEmpty(productQuery.SearchName)||p.Name.ToLower().Contains(productQuery.SearchName.ToLower()&&)) { }
    }
}
