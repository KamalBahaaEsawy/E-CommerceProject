using E_Commerce.Domain.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {
        public Task<CustomarBasket ?> CreateOrUpdateAsync(CustomarBasket basket , TimeSpan timetolive = default);
        public Task<bool> DeleteBasketAsync(string id);
        public Task<CustomarBasket ?> GetBasketAsync(string id);
    } 
}
