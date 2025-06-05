using Mono.Share.Types;
using System.ComponentModel.DataAnnotations;

namespace Mono.Course.Data
{
    public class LocationRangeModel
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public Guid? Parent { get; set; }
        public LocationType LocationType { get; set; }
    }
}
