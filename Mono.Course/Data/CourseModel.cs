using Mono.Share.Types;

namespace Mono.Course.Data
{
    public class CourseModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid InstituteId { get; set; }
        public Guid ProfessorId { get; set; }
        public virtual CategoryModel Category { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public virtual LocationRangeModel LocationRange { get; set; } = null!;
        public Guid LocationRangeId { get; set; }
        public List<Guid> StudentIds { get; set; } = [];
        public decimal Price { get; set; }
        public string? Address { get; set; }
        public List<Guid> ImageIds { get; set; } = [];
        public string? Description { get; set; }
        public int Capacity { get; set; }
        public int MinCapacity { get; set; }
        public List<DayTimeLen> Times { get; set; } = [];
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public List<string> Requirements { get; set; } = [];
        public List<Accessories> Accessories { get; set; } = [];
        public Discount Discount { get; set; }
        public Level Level { get; set; }
        public CertificateType CertificateType { get; set; }
        public bool HasDormitory { get; set; } = false;
        public float Rating { get; set; }
        public List<Comment> Comments { get; set; } = [];
        public List<Peractic> Peractics { get; set; } = [];
        public ICollection<Peresent> Peresents { get; set; } = [];
        public List<Files> Files
        { get; set; } = [];
        public bool Full { get; set; } = false;
    }
    public class Peresent
    {
        public Guid Id { get; set; }
        public DayTimeLen? DayTimeLen { get; set; }
        public ICollection<Guid> UserIds { set; get; } = [];
    }
    public class Comment
    {
        public Guid UserId { get; set; }
        public string? Description { get; set; }
        public float Rating { set; get; }
    }
    public class Peractic
    {
        public Guid Id { get; set; }
        public List<Files> FileId { get; set; } = [];
        public string Name { get; set; } = null!;
        public ICollection<PeracticSolve> Solves { get; set; } = [];
    }
    public class PeracticSolve
    {
        public Guid UserId { set; get; }
        public string? Description { get; set; }
        public float Rating { set; get; }
        public ICollection<Files> Files { get; set; } = [];
    }
}
