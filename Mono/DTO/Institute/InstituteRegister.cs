using Mono.Share.Types;
using System.ComponentModel.DataAnnotations;

namespace Mono.DTO.Institute
{
    public class InstituteRegister
    {
        [MinLength(3), MaxLength(100), Required] public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Address { get; set; }
        public Guid LocationsRange { get; set; }
        public GpsLocation? Location { get; set; }
        public bool HasParking { get; set; } = false;
        public bool HasRestRoom { get; set; } = false;
        public bool HasBuffet { get; set; } = false;
    }
}
