using Common.Share;
using Common.Type.Db;
using MongoDB.Bson.Serialization.Attributes;

namespace Micro.Auth.Models.Db
{
    public class BaseEntity
    {
        [BsonId] public Id Id { get; set; } = Guid.CreateVersion7();
        public DateTime CreateDate { get; set; } = Global.NowDateTime;
        public bool IsDeleted { get; set; } = false;
    }
}
