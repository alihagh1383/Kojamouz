using Mono.Share.Types;

namespace Mono.Course.Data
{
    public class CourseModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid Institute { get; set; }
        public Guid Professor { get; set; }
        public decimal Price { get; set; }
        public Guid LocationRange { get; set; }
        public string? Address { get; set; }
        public List<Guid> Images { get; set; } = [];
        public string? Description { get; set; }
        public int Capacity { get; set; }
        public int MinCapacity { get; set; }
        public Guid Category { get; set; }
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
        public List<Guid> StudentsUserId { get; set; } = [];
        public List<Peractic> Peractics {get; set;} = [];
        public List<Files> Files {get; set;} = [];
        public bool Full { get; set; } = false;
    }
    public class Comment
    {
        public Guid UserId { get; set; }
        public string? Description { get; set; }
        public float Rating { set; get; }
    }
    public class Peractic
    {
        public List<Files> FileId { get; set; } = [];
        public string Name {get; set;} = null!;
    }
}
