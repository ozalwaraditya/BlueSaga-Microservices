using BlueSaga.Services.AuthAPI.Models;

namespace BlueSaga.Services.AuthAPI.Services.IServices;

public interface IRabbitMQEventPublisher
{
    public void PublishEvent(EventPayload eventPayload);
}