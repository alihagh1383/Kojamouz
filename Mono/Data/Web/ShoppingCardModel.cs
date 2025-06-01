namespace Mono.Data.Web
{
    public class ShoppingCardModel
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public List<Guid> Courses { get; set; } = [];
        public bool IsActive { get; set; }
        public string? OrderId => Id.ToString() + UserId.ToString();
    }
}
