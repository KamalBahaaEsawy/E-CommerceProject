using AutoMapper;
using E_Commerce.Domain.BasketModule;
using E_Commerce.Domain.Contracts;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class BasketServices (IBasketRepository basketRepository, IMapper _mapper) : IBasketServices
    {
        public async Task<BasketDto> CreateOrUpdateBasket(BasketDto basketDto)
        {
           var Basket = _mapper.Map<CustomarBasket>(basketDto);
           var result =await basketRepository.CreateOrUpdateAsync(Basket);
           return _mapper.Map<BasketDto>(result);


        }

        public async Task<bool> DelateBasket(string id)
        {
           return await basketRepository.DeleteBasketAsync(id);
        }

        public async Task<BasketDto> GetBasket(string id)
        {
            var basket = await basketRepository.GetBasketAsync(id);
            return _mapper.Map<CustomarBasket, BasketDto>(basket!);
        }
    }
}
