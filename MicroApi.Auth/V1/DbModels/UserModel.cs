using Micro.Share;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace MicroApi.Auth.V1.DbModels
{

    public class UserModel
    {
        [BsonId] public Guid Id { get; set; } = Guid.CreateVersion7();
        [BsonRequired] public string Username { get; set; } = null!;
        public string? HashPassword { get; set; } = string.Empty;
        public Guid ProfilePicture { get; set; } = Guid.Empty;
        public string? PhoneNumber { get; set; }
        public bool PhoneIsConfirmed { get; set; } = false;
        public ICollection<OtpModel> Otps { get; set; } = [];
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string? NationalCodes { get; set; }

        public virtual StudentModel? Student { get; set; }
        public Guid StudentId { get; set; } = Guid.Empty;
        public virtual ProfessorModel? Professor { get; set; }
        public Guid ProfessorId { get; set; } = Guid.Empty;
        public virtual MarketerModel? Marketer { get; set; }
        public Guid MarketerId { get; set; } = Guid.Empty;
    }
    public class OtpModel
    {
        public string Otp { get; set; } = MrX.Web.Security.Random.String(Global.OtpLen);
        public DateTime? Date { get; set; } = Global.NowTime;
        public OtpFor For { get; set; }
    }
}
