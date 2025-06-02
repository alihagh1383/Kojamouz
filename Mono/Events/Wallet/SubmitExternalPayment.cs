using Mono.Share.Kafka;
using System.ComponentModel.DataAnnotations;

namespace Mono.Events.Wallet
{
    public record SubmitExternalPayment() : Event(nameof(Wallet), nameof(SubmitExternalPayment))
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public long? RefId { get; set; }
        public string? CardPan { get; set; }
        public string? CardHash { get; set; }
    }
}
