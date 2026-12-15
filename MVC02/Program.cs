using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Service.Classes;
using MVC02.Service.Interface;

namespace MVC02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDBContext>(Options => { Options.UseSqlServer(builder.Configuration.GetConnectionString("GymConnection")); });
            builder.Services.AddScoped<IPlaneRepo, PlanRepo>();
            builder.Services.AddScoped<IMemberShipRepo, MemberShipRepocs>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
