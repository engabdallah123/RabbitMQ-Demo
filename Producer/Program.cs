
using Producer.Minimal_APIs;
using Producer.Services;
using Shared.Configuration;

namespace Producer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // read configuration from appsettings.json
            var rabbitMQConfig = builder.Configuration.GetSection("RabbitMQConfiguration").Get<RabbitMQSetting>();
            builder.Services.AddSingleton(rabbitMQConfig);

            builder.Services.AddScoped<IRabbitMQServices,RabbitMQServices>();

            builder.Services.AddCors(Services =>
            {
                Services.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();
            app.UseCors("AllowAll");

            app.MapSendMessageEndpoint();

            app.Run();
        }
    }
}
