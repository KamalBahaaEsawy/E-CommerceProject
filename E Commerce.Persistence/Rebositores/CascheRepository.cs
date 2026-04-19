using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace E_Commerce.Persistence.Rebositores
{
    public class CascheRepository : ICascheRepository
    {
        private readonly StackExchange.Redis.IDatabase _database;
        public CascheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<string ?> Getaysnc(string id)
        {
          var result = await _database.StringGetAsync(id);
           return (result.IsNullOrEmpty? result.ToString() : null);
        }

        public async Task SetAsync(string key, string value, TimeSpan timeSpan)
        {
           await _database.StringSetAsync(key, value, timeSpan);
        }
    }
}
