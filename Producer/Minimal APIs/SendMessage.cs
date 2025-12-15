using Microsoft.AspNetCore.Mvc;
using Producer.Services;
using Shared.Message;

namespace Producer.Minimal_APIs
{
    public static class SendMessage
    {
  
        public static void MapSendMessageEndpoint(this WebApplication app)
        {
            app.MapPost("/sendmessage", async (IRabbitMQServices rabbitMQServices, MessageDemo message, [FromQuery] string bindingKey) =>
            {
                await rabbitMQServices.PublishMessage(message, bindingKey);
                return Results.Ok("Message sent to RabbitMQ successfuly");
            })
            .WithName("SendMessage");
        }

    }
}
