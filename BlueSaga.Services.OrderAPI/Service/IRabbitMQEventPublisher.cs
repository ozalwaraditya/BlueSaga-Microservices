using BlueSaga.Services.OrderAPI.Models;

namespace BlueSaga.Services.OrderAPI.Service;

public interface IRabbitMQEventPublisher
{
    public void PublishEvent(EventPayload eventPayload);
}