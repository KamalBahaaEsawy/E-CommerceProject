using AutoMapper;
using E_Commerce.Domain.Entites;
using E_Commerce.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand,BrandDto>();
            CreateMap<Type,TypeDto>();
            CreateMap<Product, ProductsDto>()
                .ForMember(p => p.ProductBrand, s => s.MapFrom(s => s.ProductBrand.Name))
                .ForMember(p => p.ProductType, p => p.MapFrom(p => p.type.Name))
                .ForMember(p => p.PictureUrl, p => p.MapFrom<ProductPictureUrlResolver>());
                
        }
    }

}
