using E_Commerce.Domain.BasketModule;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace E_Commerce.Persistence.Rebositores
{
    public class BasketRepository : IBasketRepository
    {
        private readonly StackExchange.Redis.IDatabase _database;

        BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();

        }

        public async Task<CustomarBasket?> CreateOrUpdateAsync(CustomarBasket basket, TimeSpan timetolive = default)
        {
            var Basket = JsonSerializer.Serialize(basket);
           var IsCreated =  await _database.StringSetAsync(basket.id,Basket,timetolive ==default ? TimeSpan.FromDays(7) : timetolive);
            if (IsCreated)
            {
               await GetBasketAsync(basket.id);
            }
            return null;
        }

        public Task<bool> DeleteBasketAsync(string id)
        {
            return _database.KeyDeleteAsync(id);
        }

        public async Task<CustomarBasket?> GetBasketAsync(string id)
        {
           var basket = await _database.StringGetAsync(id);
            if (basket.IsNullOrEmpty)
            {
                return null;
            }
            var bas = JsonSerializer.Deserialize<CustomarBasket>(basket!);
            return bas; 
        }
    }
}


