using Mono.Share.Types;

namespace Mono.Auth.Data
{
    public class InstituteModel
    {
        public Guid Id { get; set; }
        virtual public UserModel User { get; set; } = null!;
        public Guid UserId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Address { get; set; }
        public Guid LocationsRange { get; set; }
        public GpsLocation? Location { get; set; }
        public Guid Logo { get; set; }
        public ICollection<Guid> Images { get; set; } = [];
        public ICollection<Guid> Files { get; set; } = [];
        public List<DayTimeLen> OpenTimes { get; set; } = [];
        public bool HasParking { get; set; } = false;
        public bool HasRestRoom { get; set; } = false;
        public bool HasBuffet { get; set; } = false;
        public string? BusinessLicenseCode { get; set; }
        public Guid BusinessLicenseImage { get; set; }
        public Dictionary<string, bool> Contracts { get; set; } = [];
        public bool Veryify { get; set; } = false;
    }
}
