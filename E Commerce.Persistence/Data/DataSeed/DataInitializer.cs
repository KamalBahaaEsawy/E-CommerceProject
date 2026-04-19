using E_Commerce.Domain;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entites;
using E_Commerce.Persistence.Data.Dbcontexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _storeDbContext;
        public DataInitializer (StoreDbContext storeDbContext) 
        {
            _storeDbContext = storeDbContext;
        }
        public async Task Initialize()
        {
            try
            {
                var brand = await _storeDbContext.brands.AnyAsync();
                var type = await _storeDbContext.types.AnyAsync();
                var product = await _storeDbContext.products.AnyAsync();
                if (brand && type && product) return;
                if (!type)
                {
                   await Dataseedfromjson<ProductType, int>("types.json", _storeDbContext.types);
                }
                if (!brand)
                {
                   await Dataseedfromjson<ProductBrand, int>("brands.json", _storeDbContext.brands);
                }
                await _storeDbContext.SaveChangesAsync();
                if (!product)
                {
                   await  Dataseedfromjson<Product, int>("products.json", _storeDbContext.products);
                }
                await _storeDbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"worng {ex}");
            }

        }


        public async Task Dataseedfromjson<T, Tkey>(string filename, DbSet<T> values) where T : BaseEntity<Tkey>
        {
            try
            {

                var FilePath = @"..E Commerce.Persistence\Data\DataSeed\JasonFiles\"+filename;
                if (!File.Exists(FilePath)) throw new FileNotFoundException("not found");
                var openfile = File.OpenRead(FilePath);
                var data =await  JsonSerializer.DeserializeAsync<List<T>>(openfile, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });
                if (data != null)
                {
                  await  values.AddRangeAsync(data);
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"faild{ex}");
            }

        }
    }
}
