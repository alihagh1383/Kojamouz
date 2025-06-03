using Mono.Share.Kafka;

namespace Mono.Events.Professor
{
    public record Add() : Event(nameof(Professor), nameof(Add))
    {
        public Guid UserId { get; set; }
        public Guid InstituteID { get; set; }
        public string? Name { get; set; }
        public string Family { get; set; } = null!;
        public string? NationalCodes { get; set; }
    }
}
