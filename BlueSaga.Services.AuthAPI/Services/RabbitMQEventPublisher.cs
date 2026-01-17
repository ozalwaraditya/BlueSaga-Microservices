using System.Text;
using System.Text.Json;
using BlueSaga.Services.AuthAPI.Models;
using BlueSaga.Services.AuthAPI.Services.IServices;
using RabbitMQ.Client;

namespace BlueSaga.Services.AuthAPI.Services;

public class RabbitMQEventPublisher : IRabbitMQEventPublisher
{
    private readonly string _localhost;
    private readonly string _username;
    private readonly string _password;
    private const string EXCHANGE_NAME = "bluesaga.exchange";

    public RabbitMQEventPublisher()
    {
        _localhost = "localhost";
        _username = "guest";
        _password = "guest";
    }

    public void PublishEvent(EventPayload eventPayload)
    {
        var factory = new ConnectionFactory()
        {
            HostName = _localhost,
            UserName = _username,
            Password = _password
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(exchange: EXCHANGE_NAME, ExchangeType.Topic, durable: true, autoDelete: false,
            arguments: null);
        var json = JsonSerializer.Serialize(eventPayload);
        var body = Encoding.UTF8.GetBytes(json);

        // Publish to EXCHANGE with routing key
        channel.BasicPublish(exchange: EXCHANGE_NAME, routingKey: eventPayload.EventType, basicProperties: null,
            body: body);
    }
}