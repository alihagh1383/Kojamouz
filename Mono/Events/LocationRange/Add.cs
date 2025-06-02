using Mono.Share.Kafka;
using Mono.Share.Types;
using System.ComponentModel.DataAnnotations;

namespace Mono.Events.LocationRange
{
    public record Add() : Event(nameof(LocationRange), nameof(Add))
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public Guid? Parent { get; set; }
        public LocationType LocationType { get; set; }
    }
}
