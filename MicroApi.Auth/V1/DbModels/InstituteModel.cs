using Micro.Share;

namespace MicroApi.Auth.V1.DbModels
{
    public class InstituteModel
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = string.Empty;
        public string? Address { get; set; }
        public GpsLocation? Location { get; set; }
        public Guid Logo { get; set; }
        public ICollection<Guid> Images { get; set; } = [];
        public ICollection<Guid> Files { get; set; } = [];
        public ICollection<DayTimeLen> OpenTimes { get; set; } = [];
        public bool HasParking { get; set; } = false;
        public bool HasRestRoom { get; set; } = false;
        public bool HasBuffet { get; set; } = false;
        public string? BusinessLicenseCode { get; set; }
        public Guid BusinessLicenseImage { get; set; } = Guid.Empty;
        public Dictionary<string, bool> Contracts { get; set; } = [];
        public bool Veryify { get; set; } = false;

    }
}
