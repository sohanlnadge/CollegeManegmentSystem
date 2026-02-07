using CollegeWebApplication1.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeWebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add servics to the container.
            builder.Services.AddControllersWithViews()
                .AddJsonOptions(options=>
                { options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });

            builder.Services.AddDbContext<CollegeDBContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("CollegeConnection")));

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
