using MVC01.CustomMiddlewares;

namespace MVC01
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //// Add services for the API App
            //builder.Services.AddControllers();

            //// Useful when creating razor pages
            //builder.Services.AddMvc();

            //// Adds the least of mcv's features
            //builder.Services.AddMvcCore();

            //builder.Services.AddRazorPages();

            var app = builder.Build();

            app.UseMiddleware<RequestTimingMiddleware>();

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello"); // Request
            //    await next.Invoke();
            //    Console.WriteLine("Bye"); // Response

            //});

            // Configure the HTTP request pipeline(MiddleWare).
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();
            app.UseAuthentication();

            app.MapStaticAssets();

            // any custom routing shoud be before Default route
            // BaseUrl/Shop//11
            app.MapControllerRoute(
                name: "shop",
                pattern: "shop/{id}",
                defaults: new 
                {
                    controller = "Product",
                    action = "GetProductById"
                });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
