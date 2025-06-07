namespace MicroApi.Auth.V1.DbModels
{
    public class MarketerModel
    {
        public Guid Id { get; set; }
        public virtual UserModel? User { get; set; }
        public Guid UserId { get; set; }
    }
}
