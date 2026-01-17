using System.Text;
using System.Text.Json;
using BlueSaga.Services.Notification.Data;
using BlueSaga.Services.Notification.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BlueSaga.Services.NotificationAPI.Messaging;

public sealed class RabbitMQEventConsumer : BackgroundService
{
    private static readonly string[] QUEUES =
    {
        "notification.queue",
        "user.queue",
    };

    private const string QUEUE_NAME = "notification.queue";

    private readonly ILogger<RabbitMQEventConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMQEventConsumer(
        ILogger<RabbitMQEventConsumer> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest",
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _logger.LogInformation("RabbitMQ consumer started. Listening on queue: {Queue}", QUEUE_NAME);

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.Received += OnMessageReceivedAsync;

        // consumer.Received += async (_, ea) =>
        // {
        //     try
        //     {
        //         var message = Encoding.UTF8.GetString(ea.Body.ToArray());
        //         var eventPayload = JsonSerializer.Deserialize<EventPayload>(message);
        //
        //         if (eventPayload == null)
        //         {
        //             _logger.LogWarning("Received empty or invalid message");
        //             _channel.BasicAck(ea.DeliveryTag, false);
        //             return;
        //         }
        //
        //         _logger.LogInformation(
        //             "Event received: {EventId} | {EventType} | User {UserId}",
        //             eventPayload.EventId,
        //             eventPayload.EventType,
        //             eventPayload.UserId);
        //
        //         using var scope = _scopeFactory.CreateScope();
        //         var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        //
        //         dbContext.EventPayload.Add(eventPayload);
        //         await dbContext.SaveChangesAsync(stoppingToken);
        //
        //         _channel.BasicAck(ea.DeliveryTag, false);
        //     }
        //     catch (OperationCanceledException)
        //     {
        //         _logger.LogInformation("Message processing canceled due to shutdown");
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error processing RabbitMQ message");
        //
        //         _channel.BasicNack(ea.DeliveryTag, false, requeue: true);
        //     }
        // };

        // _channel.BasicConsume( queue: QUEUE_NAME, autoAck: false, consumer: consumer);
        
        foreach (var queue in QUEUES)
        {
            _channel.BasicConsume(queue: queue, autoAck: false, consumer: consumer);

            _logger.LogInformation("Listening on queue: {Queue}", queue);
        }
        
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task OnMessageReceivedAsync(object sender, BasicDeliverEventArgs ea)
    {
        try
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            var eventPayload = JsonSerializer.Deserialize<EventPayload>(message);

            if (eventPayload == null)
            {
                _logger.LogWarning("Invalid message received");
                _channel!.BasicAck(ea.DeliveryTag, false);
                return;
            }

            // Validate required fields
            if (string.IsNullOrEmpty(eventPayload.UserId))
            {
                _logger.LogWarning(
                    "Event {EventId} has null UserId. Discarding message.",
                    eventPayload.EventId);
                _channel!.BasicAck(ea.DeliveryTag, false); // ← Acknowledge to prevent requeue
                return;
            }

            _logger.LogInformation(
                "Event received: {EventId} | {EventType} | User {UserId}",
                eventPayload.EventId,
                eventPayload.EventType,
                eventPayload.UserId);

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            dbContext.EventPayload.Add(eventPayload);
            await dbContext.SaveChangesAsync();

            _channel!.BasicAck(ea.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing RabbitMQ message");
            _channel!.BasicNack(ea.DeliveryTag, false, requeue: true);
        }
    }
    
    public override void Dispose()
    {
        try
        {
            _channel?.Close();
            _connection?.Close();
        }
        catch
        {
            // Ignore shutdown exceptions
        }

        base.Dispose();
    }
}
