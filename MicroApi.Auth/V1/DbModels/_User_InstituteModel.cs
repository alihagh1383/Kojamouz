namespace MicroApi.Auth.V1.DbModels
{
    public class _User_InstituteModel
    {
        public virtual UserModel? User { get; set; }
        public Guid UserId { get; set; }
        public Guid InstituteId { get; set; }
        public virtual InstituteModel? Institute { get; set; }
        public bool IsOwner { get; set; }
    }
}
