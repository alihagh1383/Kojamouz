using Mono.Share.Types;
using DayOfWeek = Mono.Share.Types.DayOfWeek;

namespace Mono.DTO.Institute
{
    public class InstituteGetMe
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Address { get; set; }
        public Guid LocationsRange { get; set; }
        public GpsLocation? Location { get; set; }
        public Guid Image { get; set; }
        public Dictionary<DayOfWeek, DayTimes> OpenTimes { get; set; } = [];
        public bool HasParking { get; set; } = false;
        public bool HasRestRoom { get; set; } = false;
        public bool HasBuffet { get; set; } = false;
        public Dictionary<string, bool> Contracts { get; set; } = [];
    }
}
