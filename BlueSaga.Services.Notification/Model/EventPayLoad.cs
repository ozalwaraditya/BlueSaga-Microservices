using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSaga.Services.Notification.Model;

[Table("notification", Schema = "bs_app")]
public class EventPayload
{
    [Key]
    [Column("event_id")]
    public string EventId { get; set; }
    
    [Column("event_type")]
    public string EventType { get; set; }
    
    [Column("user_id")]
    public string UserId { get; set; }
    
    [Column("data")]
    public string Data { get; set; }
    
    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    
    [Column("source")]
    public string Source { get; set; }
}
