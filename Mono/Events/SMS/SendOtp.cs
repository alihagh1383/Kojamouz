using Mono.Share.Kafka;
using System.ComponentModel.DataAnnotations;

namespace Mono.Events.SMS
{
    public record SendOtp() : Event(nameof(SMS), nameof(SendOtp))
    {
        public Guid UserId { get; set; }
        public string Phone { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
