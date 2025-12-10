using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using VTSsalesApp.Data;
using VTSsalesApp.Services.Implementations;
using VTSsalesApp.Services.Interfaces;

namespace VTSsalesApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //1. DB DI
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //2.Services Layer DI
            builder.Services.AddScoped<Localize_Interface, Localize>();
            builder.Services.AddScoped<AuthService_Interface, AuthService>();
            builder.Services.AddScoped<Categories_Interface, CategoryService>();
            builder.Services.AddScoped<Products_Interface, ProductService>();
            builder.Services.AddScoped<CustomerService_Interface,CustomerService>();
            builder.Services.AddScoped<InvoiceService_Interface, InvoiceService>();


            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddHttpContextAccessor();

            // Session Services
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(3);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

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
            app.UseStaticFiles();

            

            app.Use(async (context, next) =>
            {
                string cookies = string.Empty;
                if (context.Request.Cookies.TryGetValue("Language", out cookies))
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(cookies);
                    System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(cookies);
                }
                else
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en");
                    System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en");
                }
                await next.Invoke();
            });
            app.UseSession(); 
            app.UseMiddleware<SessionMiddleware>();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
