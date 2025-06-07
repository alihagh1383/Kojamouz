namespace MicroApi.Auth.V1.DbModels
{
    public class _Institute_LocationRangeModel
    {
        public virtual LocationRangeModel? LocationRange { get; set; }
        public Guid LocationRangeId { get; set; } 
        public Guid InstituteId { get; set; }
        public virtual InstituteModel? Institute { get; set; }
    }
}
