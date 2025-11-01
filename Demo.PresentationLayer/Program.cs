using Demo.BusinessLogicLayer.Repositories;
using Demo.DataAccessLayer.Data.Contexts;
using Demo.DataAccessLayer.Models;
using Demo.PresentationLayer.Controllers;
using Microsoft.EntityFrameworkCore;
using Demo.BusinessLogicLayer.Interfaces;

namespace Demo.PresentationLayer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



                                            //**********//Connscting DB//***************//
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            /*            builder.Services.AddScoped<ApplicationDbContext>(); // register services in dependency injection container
            */

            /* builder.Services.AddScoped<ApplicationDbContext>();*/
/*            builder.Services.AddDbContext<ApplicationDbContext>();
*//*            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
*/

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer( builder.Configuration.GetConnectionString("DefaultConnection") );
            });



            builder.Services.AddScoped<DepartmentController>(); //Allow DI for it

            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>(); //Allow DI for it



            var app = builder.Build();
            //**********//Connscting DB//***************//
           


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            /*app.UseAuthorization();*/

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
