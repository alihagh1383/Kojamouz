using Mono.Share.Kafka;

namespace Mono.Events.Institute
{
    public record UploadFile() : Event(nameof(Institute), nameof(UploadFile))
    {
        public Guid InstituteId { get; set; }
        public Guid FileId { get; set; }  
    }
}
