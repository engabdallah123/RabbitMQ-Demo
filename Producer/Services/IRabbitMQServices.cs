namespace Producer.Services
{
    public interface IRabbitMQServices
    {
        public Task PublishMessage<T>(T message, string bindingKey);
    }
}
