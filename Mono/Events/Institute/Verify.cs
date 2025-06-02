using Mono.Share.Kafka;

namespace Mono.Events.Institute
{
    public record Verify() :Event(nameof(Institute), nameof(Verify)) 
    {
        public Guid InstituteId { get; set; } 
    }
}