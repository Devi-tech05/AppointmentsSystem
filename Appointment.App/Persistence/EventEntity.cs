using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Appointments.App.Persistence;

public class EventEntity
{
    [Key]
    public Guid EventId { get; set; }

    public Guid AggregateId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public DateTime EventTimestamp { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string Payload { get; set; } = string.Empty;
    public int Version { get; set; }
}
