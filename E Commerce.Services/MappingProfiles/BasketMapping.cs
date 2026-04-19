using AutoMapper;
using E_Commerce.Domain.BasketModule;
using E_Commerce.Shared.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class BasketMapping : Profile
    {
        public BasketMapping()
        {
            CreateMap<CustomarBasket,BasketDto>().ReverseMap();
            CreateMap<BasketItem,BasketItemDto>().ReverseMap();
        }
    }
}
