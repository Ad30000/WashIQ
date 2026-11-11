using Smart_X_system_API.Services;

namespace Smart_X_system_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            // Microsoft,(n.d)
            builder.Services.AddSingleton<SensorService>();
            builder.Services.AddSingleton<TelemetryService>();
            builder.Services.AddSingleton<CommandStreamService>();
            builder.Services.AddSingleton<NetworkGraphService>();
            builder.Services.AddSingleton<RecommendationService>();
            builder.Services.AddSingleton<AttachmentService>();
            builder.Services.AddSingleton<TelemetryBatchService>();
            builder.Services.AddSingleton<DeploymentValidationService>();

            builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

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

//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0&utm_source=chatgpt.com