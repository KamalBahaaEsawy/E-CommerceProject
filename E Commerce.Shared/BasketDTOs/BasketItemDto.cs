using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.BasketDTOs
{
    public record BasketItemDto  (int id,string ProductName , string PictureUrl, decimal Price , int quantity  );
       
}
