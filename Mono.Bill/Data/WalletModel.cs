
using System.ComponentModel.DataAnnotations;

namespace Mono.Bill.Data
{
    public class WalletModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? InstituteId { get; set; }
        public decimal Balance { get; set; }
        public string InviteCode { get; set; } = MrX.Web.Security.Random.String(8);
        public Guid? inviter { get; set; }
        public List<Transition> Transitions { get; set; } = [];
    }
    public class Transition
    {
        [Key] public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }
        public bool IsOut { get; set; }
        public string? For { get; set; }
        public string? From { get; set; }
        public string? Description { get; set; }
    }
}
