using System.ComponentModel.DataAnnotations;

namespace Mono.Data.Bill
{
    public class ExternalPaymentModel
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; } 
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public string Authority { get; set; } = null!;
        public decimal Fee { get; set; }
        [Url] public string PayUrl { get; set; } = null!;
        public bool IsPayed { get; set; } = false;
        public bool IsPaying { get; set; } = true;
        public long? RefId { get; set; } 
        public string? CardPan {  get; set; }
        public string? CardHash { get; set; }
    }
}
