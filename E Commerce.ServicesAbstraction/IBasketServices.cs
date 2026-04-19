using E_Commerce.Shared.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServicesAbstraction
{
    public interface IBasketServices
    {
         Task <BasketDto> CreateOrUpdateBasket(BasketDto basketDto); 
         Task <BasketDto> GetBasket  (string id);
         Task<bool> DelateBasket (string id);
    }
}
