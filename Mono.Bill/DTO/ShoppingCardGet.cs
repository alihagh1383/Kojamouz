namespace Mono.Bill.DTO
{
    public class ShoppingCardGet
    {
        public Guid Id { get; set; }
        public List<Guid> Courses { get; set; } = [];
        public bool IsActive { get; set; }
    }
}
