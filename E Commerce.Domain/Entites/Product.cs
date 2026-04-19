using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entites
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public ProductType type { get; set; } = default!;
        public int BrandtId { get; set; }
        public ProductBrand ProductBrand { get; set; } = default!;
        public int Typeid { get; set; } 
    }
}
