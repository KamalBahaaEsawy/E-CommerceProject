using AutoMapper;
using E_Commerce.Domain.Entites;
using E_Commerce.Shared.DTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver (IConfiguration _configuration): IValueResolver<Product, ProductsDto, string>
    {
        public string Resolve(Product source, ProductsDto destination, string destMember, ResolutionContext context)
        {
           if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            if (source.PictureUrl.StartsWith("http")) return source.PictureUrl;

            var url = _configuration.GetSection("URLs")["BaseUrl"];
            if (url is not null) return string.Empty;
            
            return $"{url},{source.PictureUrl}"; ;
        }
    }
}
