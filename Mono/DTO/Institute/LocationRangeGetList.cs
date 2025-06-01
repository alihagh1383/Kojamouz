using System.ComponentModel.DataAnnotations;

namespace Mono.DTO.Institute
{
    public class LocationRangeGetList
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public List<LocationRangeGetList> Children { get; set; } = [];
    }
}
