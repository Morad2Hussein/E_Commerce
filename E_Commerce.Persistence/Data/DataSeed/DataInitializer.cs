//using E_Commerce.Domain.Cantracts;
//using E_Commerce.Domain.Entities.Shared;
//using E_Commerce.Persistence.Data.DbContexts;
//using Microsoft.EntityFrameworkCore;
//using System.Text.Json;

//namespace E_Commerce.Persistence.Data.DataSeed
//{
//    public class DataInitializer : IDataInitializer
//    {
//        private readonly StoreDbContext _dbcontext;

//        public DataInitializer(StoreDbContext context)
//        {
//            _dbcontext = context;
//        }
//        public async Task InitializerAsAsync()
//        {
//            #region check if i have data in the database or not  in the Product - ProductTypes - ProductBrands 
//            // check if i have data in the database or not  in the Product - ProductTypes - ProductBrands
//            var HasProducts = await _dbcontext.Products.AnyAsync();
//            var HasProductTypes = await _dbcontext.ProductTypes.AnyAsync();
//            var HasProductBrands = await _dbcontext.ProductBrands.AnyAsync();
//            if(HasProducts && HasProductTypes && HasProductBrands) return;
//            #endregion
//            #region Seed Data from Json Files

//            try
//            {
//                if (!HasProductBrands)

//                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbcontext.ProductBrands);

//                if (!HasProductTypes)

//                {
//                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbcontext.ProductTypes);
//                await _dbcontext.SaveChangesAsync();
//            }
//                if (!HasProducts)

//                {
//                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbcontext.Products);
//                    await _dbcontext.SaveChangesAsync();
//                }
//            }catch(Exception ex)
//            {
//                throw new Exception("An error occurred while initializing data.", ex);
//            }


using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbcontext;

        public DataInitializer(StoreDbContext context)
        {
            _dbcontext = context;
        }

        public async Task InitializerAsAsync()
        {
            #region check if i have data in the database or not  in the Product - ProductTypes - ProductBrands 
            // check if i have data in the database or not  in the Product - ProductTypes - ProductBrands
            var HasProducts = await _dbcontext.Products.AnyAsync();
            var HasProductTypes = await _dbcontext.ProductTypes.AnyAsync();
            var HasProductBrands = await _dbcontext.ProductBrands.AnyAsync();

            if (HasProducts && HasProductTypes && HasProductBrands) return;
            #endregion

            #region Seed Data from Json Files
            try
            {
                if (!HasProductBrands)
                {
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbcontext.ProductBrands);
                    // Saving here ensures Brands exist before Products reference them
                    await _dbcontext.SaveChangesAsync();
                }

                if (!HasProductTypes)
                {
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbcontext.ProductTypes);
                    await _dbcontext.SaveChangesAsync();
                }

                if (!HasProducts)
                {
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbcontext.Products);
                    await _dbcontext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while initializing data.", ex);
            }
            #endregion
        }

        #region HelperMethods
        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            // Use AppDomain.CurrentDomain.BaseDirectory to find the files in the execution folder
            var FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "DataSeed", "JSONFiles", fileName);

            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"JSON file {fileName} is not found at {FilePath}");

            try
            {
                using var DataStream = File.OpenRead(FilePath);
                var Data = await JsonSerializer.DeserializeAsync<List<T>>(DataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });

                if (Data is not null && !dbset.Any())
                {
                    await dbset.AddRangeAsync(Data);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while seeding data from {fileName}.", ex);
            }
        }
        #endregion
    }
}