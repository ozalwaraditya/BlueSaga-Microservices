using RabbitMQ.Client;

namespace BlueSaga.Services.NotificationAPI.Messaging;

public class RabbitMQSetupService
{
    private const string EXCHANGE_NAME = "bluesaga.exchange";
    private const string NOTIFICATION_QUEUE = "notification.queue";
    private const string AUTH_QUEUE = "user.queue";
    
    public void SetupRabbitMQ()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        // Exchange Declaration
        channel.ExchangeDeclare(exchange: EXCHANGE_NAME, type: ExchangeType.Topic, durable: true);

        // Queue Declaration
        channel.QueueDeclare(queue: NOTIFICATION_QUEUE, durable: true, exclusive: false, autoDelete: false);
        channel.QueueDeclare(queue: AUTH_QUEUE, durable: true, exclusive: false, autoDelete: false);

        // Queue - Exchange Binding 
        channel.QueueBind(queue: NOTIFICATION_QUEUE, exchange: EXCHANGE_NAME, routingKey: "order.*"); 
        channel.QueueBind(queue: NOTIFICATION_QUEUE, exchange: EXCHANGE_NAME, routingKey: "payment.*"); 

        channel.QueueBind(queue: AUTH_QUEUE, exchange: EXCHANGE_NAME, routingKey: "user.*"); 
        
    }
}