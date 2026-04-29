using E_Commerce.Shared;
using E_Commerce.Shared.ComminResult;
using E_Commerce.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServicesAbstraction
{
    public interface IProductService
    {
        public Task< PagninatedResult<ProductsDto>> GetAllAysnc(ProductQueryParams productQuery);
        public Task <Result<ProductsDto >> GetById (int id);
        public Task<IEnumerable<BrandDto>> GetAllBrandsAysnc();
        public Task<IEnumerable<TypeDto>> GetAllTypeAysnc();


    }
}
