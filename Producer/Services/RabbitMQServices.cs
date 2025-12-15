using RabbitMQ.Client;
using Shared.Configuration;
using System.Text;
using System.Text.Json;

namespace Producer.Services
{
    public class RabbitMQServices : IRabbitMQServices
    {
        private readonly RabbitMQSetting configuration;
        private readonly ConnectionFactory _factory;

        public RabbitMQServices(RabbitMQSetting _configuration)
        {
            configuration = _configuration;
            _factory = new ConnectionFactory
            {
                HostName = configuration.Server,
                UserName = configuration.UserName,
                Password = configuration.Password
            };
        }

        public async Task PublishMessage<T>(T message,string bindingKey)
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

           await channel.ExchangeDeclareAsync(
                exchange: configuration.ExchangeName,
                type: ExchangeType.Topic);

            // Headers Exchange Example for producer => just remove the binding key and send headers in properties and change exchange type to Headers
            //var properties = new BasicProperties
            //{
            //    Headers = new Dictionary<string, object>
            //    {
            //        {"name","abdallah" }
            //    } 
            //};

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            await channel.BasicPublishAsync(
                exchange: configuration.ExchangeName,
                routingKey: bindingKey,
                body: body
            );
        }
    }
}
