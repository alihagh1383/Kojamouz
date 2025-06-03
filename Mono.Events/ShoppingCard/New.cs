using Mono.Share.Kafka;

namespace Mono.Events.ShoppingCard
{
    public record New() : Event(nameof(ShoppingCard), nameof(New))
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
    }
}
