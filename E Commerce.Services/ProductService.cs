using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entites;
using E_Commerce.Services.Specifications;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.ComminResult;
using E_Commerce.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class ProductService (IUnitOfWork _unitOfWork , IMapper _mapper) : IProductService
    {
        public  async Task <PagninatedResult<ProductsDto>> GetAllAysnc(ProductQueryParams productQuery)
        {
           var spec =new ProductWithTybeAndBrandSpecifications (productQuery);
           var allproduct = await _unitOfWork.genericRebository<Product, int>().GetAllAysnc(spec);
           
           var data =  _mapper.Map<IEnumerable<ProductsDto>>(allproduct);
            var CountOfReturendData = data.Count();
            var productcountspec = new ProductCountSpecification(productQuery);
            var count =await _unitOfWork.genericRebository<Product,int>().GetCountAsync(productcountspec);
           
           return new PagninatedResult<ProductsDto> (productQuery.PageSize,CountOfReturendData,count, data);
        }

        public async Task<IEnumerable<BrandDto>> GetAllBrandsAysnc()
        {
           var allBrands = await _unitOfWork.genericRebository<ProductBrand, int>().GetAllAysnc();
            return _mapper.Map<IEnumerable<BrandDto>>(allBrands);
        }

        public async Task<IEnumerable<TypeDto>> GetAllTypeAysnc()
        {
            var alltybe =await _unitOfWork.genericRebository<ProductType, int>().GetAllAysnc();
            return  _mapper.Map<IEnumerable<TypeDto>>(alltybe);
        }

        public async Task<Result<ProductsDto>> GetById(int id)
        {
            var spec = new ProductWithTybeAndBrandSpecifications(id);

            var product =await _unitOfWork.genericRebository<Product,int>().GetById(spec);
            if (product is not null)
            {
                return _mapper.Map<ProductsDto>(product);
            }
            else
            {
                return Error.NotFound();
            }   
        }
    }
}
