using Mono.Share.Kafka;

namespace Mono.Events.User
{
    public record AddRoule() : Event(nameof(User), nameof(AddRoule))
    {
        public Guid UserId { get; set; }
        public string Roule { get; set; } = null!;
    }
}
