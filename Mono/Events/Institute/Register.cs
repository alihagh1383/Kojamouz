using Mono.Share.Kafka;
using Mono.Share.Types;
using System.ComponentModel.DataAnnotations;

namespace Mono.Events.Institute
{
    public record Register() : Event(nameof(Institute), nameof(Register))
    {
        public  Guid UserId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public Guid LocationsRange { get; set; }
        public GpsLocation? Location { get; set; }
        public bool HasParking { get; set; } = false;
        public bool HasRestRoom { get; set; } = false;
        public bool HasBuffet { get; set; } = false;
    }
}
