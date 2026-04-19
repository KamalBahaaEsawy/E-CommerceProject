using E_Commerce.Domain.Contracts;
using E_Commerce.ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class CascheService (ICascheRepository _cascheRepository) : ICascheServices
    {
        public async Task<string?> GetCascheAysnc(string key)
        {
           var result =await _cascheRepository.Getaysnc(key);
            return result;
        }

        public async Task SetCascheAsync(string key, object value, TimeSpan timeSpan)
        {
            var valuestring = JsonSerializer.Serialize(value);
           await _cascheRepository.SetAsync(key, valuestring, timeSpan);
            
        }
    }
}
