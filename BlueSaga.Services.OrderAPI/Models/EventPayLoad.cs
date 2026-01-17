namespace BlueSaga.Services.OrderAPI.Models;

// Generic Event Envelope - ALL events follow this structure
public class EventPayload
{
    public string EventId { get; set; } = Guid.NewGuid().ToString();        
    public string EventType { get; set; }  
    public string UserId { get; set; }       
    public string Data { get; set; }              
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;       
    public string Source { get; set; }  = "OrderService";    
}