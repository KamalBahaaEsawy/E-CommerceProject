using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServicesAbstraction
{
    public interface ICascheServices
    {
       public Task<string?> GetCascheAysnc(string key);
       public Task SetCascheAsync(string key, object value , TimeSpan timeSpan);
    }
}
