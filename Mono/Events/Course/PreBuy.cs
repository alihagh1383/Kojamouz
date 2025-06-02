using Mono.Share.Kafka;

namespace Mono.Events.Course
{
    public record PreBuy() : Event(nameof(Course), nameof(PreBuy))
    {
        public Guid CourseId { get; set; }
        public Guid UserID { get; set; }
        public decimal Price { get; set; } 
    }
}
