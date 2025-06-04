namespace Mono.Bill.Data
{
    public class CourseModel
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public bool buyable { get; set; } = true;
        public List<Guid> StudentsUserId { get; set; } = [];
        public int Capacity { get; set; }
        public Guid InstituteId { get; set; }
    }
}
