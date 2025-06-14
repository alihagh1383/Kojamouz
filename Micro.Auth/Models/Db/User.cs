using Common.Type.Db;
using Common.Type.Enum;
using MongoDB.Bson.Serialization.Attributes;

namespace Micro.Auth.Models.Db
{
    public class User : BaseEntity
    {
        public Username UserName { get; set; } = null!;
        public Email? Email { get; set; } = null;
        public Phone? Phone { get; set; } = null;
        public Password? Password { get; set; } = null;
        public bool? IsEmailConfirmed { get; set; } = null;
        public bool? IsPhoneConfirmed { get; set; } = null;
        public ICollection<Otp> Otps { get; set; } = [];
        public ICollection<string> Roles { get; set; } = [];
    }
    [BsonNoId]
    public class Otp
    {
        public string OtpCode { get; set; } = MrX.Web.Security.Random.String(8);
        public OtpType OtpFor { get; set; }
    }

}
