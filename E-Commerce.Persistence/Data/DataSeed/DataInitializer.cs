using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InitializeAsync()
        {
            try
            {
                var hasProducts = await _dbContext.Products.AnyAsync();
                var hasBrands = await _dbContext.ProductBrands.AnyAsync();
                var hasTypes = await _dbContext.ProductTypes.AnyAsync();
                var hasDeliveryMethods = await _dbContext.Set<DeliveryMethod>().AnyAsync();
                if (hasBrands && hasTypes && hasProducts && hasDeliveryMethods) return;

                if (!hasBrands) 
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                if (!hasTypes)
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
                await _dbContext.SaveChangesAsync();

                if (!hasProducts)
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                if (!hasDeliveryMethods)
                    await SeedDataFromJsonAsync<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error During Data Seed : {ex}");
            }
        }


        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbSet) where T : BaseEntity<TKey>
        {
            //Create File Path
            //C: \Users\fatimahalzahraa\source\repos\E - CommerceSolution\E - Commerce.Persistence\Data\DataSeed\JSONFiles\brands.json
            var filePath = @"..\E-Commerce.Persistence\Data\DataSeed\JSONFiles\" + fileName;

            //Check if file exists
            if(!File.Exists(filePath)) throw new FileNotFoundException();

            try
            {
                //Open Stream in-case of large files
                using var stream = File.OpenRead(filePath);

                //Deserialize the data
                var data = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions() 
                { 
                    PropertyNameCaseInsensitive = true
                });


                //Add data to DbSet
                if (data != null) 
                    await dbSet.AddRangeAsync(data);//No need to AddRangeAsync because it did not talk to database we just add it to match our Async follow

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading JSON File Name : {fileName}, Exception : {ex}");
            }

        }
    }
}
