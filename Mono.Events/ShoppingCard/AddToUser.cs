using Mono.Share.Kafka;

namespace Mono.Events.ShoppingCard
{
    public record AddToUser() : Event(nameof(ShoppingCard), nameof(AddToUser))
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
    }
}
