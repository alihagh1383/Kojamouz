using Mono.Share.Kafka;

namespace Mono.Events.ShoppingCard
{
    public record AddCourse() : Event(nameof(ShoppingCard), nameof(AddCourse))
    {
        public Guid CardId { get; set; }
        public Guid CourseId { get; set; }
    }
}
