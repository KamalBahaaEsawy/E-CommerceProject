using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface ICascheRepository
    {
        public Task<string?> Getaysnc(string key);
       public Task SetAsync(string key, string value , TimeSpan timeSpan);
    }
}
