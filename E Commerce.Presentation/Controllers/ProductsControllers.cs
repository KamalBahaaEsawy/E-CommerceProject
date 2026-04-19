using E_Commerce.Presentation.Attributes;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsControllers(IProductService _productService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagninatedResult<ProductsDto>>> GetAllProductAysnc([FromQuery] ProductQueryParams productQuery)
        {
            var products = await _productService.GetAllAysnc(productQuery);
            return Ok(products);
        }

        [HttpGet("{id}")]
        [RedisCacheAttribute]
        public async Task<ActionResult<ProductsDto>> GetProductByIdAysnc(int id)
        {
            var product = await _productService.GetById(id);
            return Ok(product);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrandsAysnc()
        {
           var brands =await _productService.GetAllBrandsAysnc();
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypeAysnc()
        {
            var types =await _productService.GetAllTypeAysnc();
            return Ok(types);
        }
    }
}
