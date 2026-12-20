using ListeCourses.DataAccess.Contexts;
using ListeCourses.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ListeCourses.AppWebAspNetCoreMvcAvecEfCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Configuration de la connexion à SQL Server
            builder.Services.AddDbContext<ListeCourseDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Injection du repository
            builder.Services.AddScoped<IListeCourseRepository, ListeCourseRepository>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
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
