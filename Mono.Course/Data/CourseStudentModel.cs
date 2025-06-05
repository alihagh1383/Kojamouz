using Mono.Share.Types;

namespace Mono.Course.Data
{
    public class CourseStudentModel
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        public List<Presence> Presences { get; set; } = [];
        public List<Peractic> Peractics { get; set; } = [];
        public float? score { get; set; }
        public class Peractic
        {
            public List<Files> FileId { get; set; } = [];
            public string Name { get; set; } = null!;
            public float? score { get; set; }
        }
    }

   
}