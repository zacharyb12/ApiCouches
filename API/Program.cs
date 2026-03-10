
using API.Repository;
using BLL.Repository;
using DAL.Repository;
using Scalar.AspNetCore;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Configuration des Injections de dépendances de toutes les couches :

            // API
            builder.Services.AddScoped<ITestService,TestService>();

            //BLL
            builder.Services.AddScoped<ITestServiceBLL,TestServiceBLL>();

            //DAL
            builder.Services.AddScoped<ITestServiceDal,TestServiceDAL>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();


            //UserApi1 u1 = new();

            //UserApi2 u2 = TestService.UserToUser2(u1);
        }
    }
}
