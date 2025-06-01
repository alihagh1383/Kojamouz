using Mono.Share.Kafka;

namespace Mono.Events.User
{
    public record Register() : Event(nameof(User), nameof(Register))
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = null!;
        public string? Password { get; set; }
        public string? Phone { get; set; }
    }
}
