using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MicroApi.Auth.V1.DbModels
{
    public class StudentModel
    {
        public Guid Id { get; set; }
        public virtual UserModel? User { get; set; }
        public Guid UserId { get; set; }
    }
}
