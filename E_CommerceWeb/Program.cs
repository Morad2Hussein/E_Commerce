

using E_CommerceWeb.CostomMiddleWare;

namespace E_CommerceWeb
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(typeof(ServicesAssemblyReference).Assembly);
            //builder.Services.AddAutoMapper(x => x.AddProfile<ProductProfiles>());
            //builder.Services.AddTransient<ProductPictureUrlResolver>();
            builder.Services.AddScoped<IProductServices, ProductServices>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(
                sp =>
                {
                    return  ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!);
                });
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<ICacheServices, CacheServices>();
            #endregion
            var app = builder.Build();

            #region Data Seeding 

            await app.MigrateDatabaseAsync();
            await app.SeedDatabaseAsync();

            #endregion

            app.UseMiddleware<ExceptionHandlerMiddleWare>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAuthorization();


            app.MapControllers();

            await app.RunAsync();
        }
    }
}
