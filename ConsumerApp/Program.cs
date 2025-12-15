using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace ConsumerApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var configuraton = new ConfigurationBuilder().
                                SetBasePath(AppContext.BaseDirectory)
                                .AddJsonFile("appsettings.json",optional:false,reloadOnChange:true)
                                .Build();

            var rabbitMQSetting = configuraton.GetSection("RabbitMQConfiguration").Get<RabbitMQSetting>();

            var factory = new ConnectionFactory
            {
                HostName = rabbitMQSetting.Server,
                UserName = rabbitMQSetting.UserName,
                Password = rabbitMQSetting.Password
            };
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            

            await channel.ExchangeDeclareAsync(
                exchange: rabbitMQSetting.ExchangeName,
                type: ExchangeType.Topic
            );

            // `Headers` Exchange Example for consumer => just change exchange type to Headers and add binding arguments
            var bindingArgument = new Dictionary<string, object>
            {
                { "x-match","all" },
                {  "name","abdallah" },
                {  "age","22"}
            };

            var queueName = channel.QueueDeclareAsync().Result.QueueName;
            await channel.QueueBindAsync(
                queue: queueName,
                exchange: rabbitMQSetting.ExchangeName,
                routingKey: rabbitMQSetting.BindingKey,
                arguments:null
            );

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, arg) =>
            {
                var body = arg.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"Received First App: {message}");
                await Task.CompletedTask;
            };

            await channel.BasicConsumeAsync(
                queue: queueName,
                autoAck: true,
                consumer: consumer
            );

            Console.WriteLine("Waiting for messages...");
            Console.ReadLine();

        }
    }
}
