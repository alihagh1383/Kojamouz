using Mono.Share.Kafka;
using Mono.Share.Types;
using System.ComponentModel.DataAnnotations;

namespace Mono.Events.Category
{
    public record Edit() : Event(nameof(LocationRange), nameof(Edit))
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public Guid? Parent { get; set; }
        public string? Image { get; set; }
    }
}
