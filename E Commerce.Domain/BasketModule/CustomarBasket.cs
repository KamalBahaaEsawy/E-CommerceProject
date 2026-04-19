using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.BasketModule
{
    public class CustomarBasket
    {
        public string id { get; set; } = default!;
        ICollection<BasketItem> items { get; set; } = [];
    }
}
