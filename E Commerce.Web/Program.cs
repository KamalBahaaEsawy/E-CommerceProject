
using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DataSeed;
using E_Commerce.Persistence.Data.Dbcontexts;
using E_Commerce.Persistence.Rebositores;
using E_Commerce.Persistence.Unitofwoek;
using E_Commerce.Services;
using E_Commerce.Services.MappingProfiles;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Web.CustomeMiddlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace E_Commerce.Web
{
    public class Program
    {
        public static async void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options => { options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });
            builder.Services.AddScoped<IDataInitializer,DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IProductService,ProductService>();
            builder.Services.AddAutoMapper(typeof(servicesAssemblyReferances).Assembly);
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp => (ConnectionMultiplexer.Connect(builder .Configuration.GetConnectionString("connectionmulitblixer"))));
            builder.Services.AddScoped<ICascheRepository, CascheRepository>();
            builder.Services.AddScoped<ICascheServices, CascheService>();

            var app = builder.Build();
            var scoped = app.Services.CreateScope();
            var context = scoped.ServiceProvider.GetRequiredService<StoreDbContext>();
            if (context.Database.GetPendingMigrations().Any())
                context.Database.Migrate();
            var initialize = scoped.ServiceProvider.GetRequiredService<DataInitializer>();
            await initialize.Initialize();

            app.UseMiddleware<ExceptionHandlerMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
