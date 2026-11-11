using Smart_X_system.Services;

namespace Smart_X_system
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Microsoft,(n.d)
            builder.Services.AddHttpClient<SensorApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
            });

            builder.Services.AddHttpClient<TelemetryApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
            });

            builder.Services.AddHttpClient<ContextApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
            });

            builder.Services.AddHttpClient<AttachmentApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
            });

            builder.Services.AddHttpClient<CommandStreamApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
            });

            builder.Services.AddHttpClient<NetworkGraphApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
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

//Title: Make HTTP requests with IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0&utm_source=chatgpt.com
