using Microsoft.OpenTelemetry;
using kv.Services;

namespace kv
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.UseMicrosoftOpenTelemetry(options =>
            {
                options.Exporters = ExportTarget.AzureMonitor;

                options.AzureMonitor.ConnectionString =
                    builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
            });

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<KeyVaultService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
