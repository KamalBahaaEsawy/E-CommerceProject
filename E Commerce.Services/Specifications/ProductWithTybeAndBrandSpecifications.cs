using E_Commerce.Domain.Entites;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications
{
    public class ProductWithTybeAndBrandSpecifications : BaseSpecifications<Product, int>
    {
        public ProductWithTybeAndBrandSpecifications(int id) : base(p=>p.Id==id)
        {
            Addinclude(p => p.type);
            Addinclude(p=>p.ProductBrand);
        }

        public ProductWithTybeAndBrandSpecifications(ProductQueryParams productQuery) :
            base(p => (!productQuery.BrandId.HasValue || p.BrandtId==productQuery.BrandId)&&
            (!productQuery.TypeId.HasValue||p.Typeid==productQuery.TypeId)&&
            (string.IsNullOrEmpty(productQuery.SearchName)||p.Name.ToLower().Contains(productQuery.SearchName.ToLower())))
        {
            Addinclude (p => p.ProductBrand);
            Addinclude (p=>p.type);
            switch (productQuery.Sort)
            {
                case ProductSortingOptions .NameAsc :
                   addorderbyasc(p=>p.Name);
                    break;
                case ProductSortingOptions .NameDecs :
                    addorderbydecs(p=>p.Name);
                    break;
                case ProductSortingOptions.PriceAsc :
                    addorderbyasc(p=>p.Price);
                    break;
                default:
                    addorderbyasc (p=>p.Price);
                    break;

            }
            Pagenation(productQuery.PageSize,productQuery.PageIndex);
        }
    }
}
