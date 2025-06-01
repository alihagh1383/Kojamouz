using Mono.Share.Kafka;

namespace Mono.Events.User
{
    public record PhoneConfierm() : Event(nameof(User), nameof(PhoneConfierm))
    {
        public Guid Id { get; set; }
        public string? Phone { get; set; }
    }
}
