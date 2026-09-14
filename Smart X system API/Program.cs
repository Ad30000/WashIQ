using Smart_X_system_API.Services;

namespace Smart_X_system_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddSingleton<SensorService>();
            builder.Services.AddSingleton<TelemetryService>();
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