using Microsoft.EntityFrameworkCore;
using Mono.Auth.Data.Db;
using MrX.Web.Security;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Mono.Auth.Data
{
    public class UserModel
    {
        [Key] public Guid Id { get; set; } = Guid.CreateVersion7();
        public UserModel? User { get; set; }
        [Required, MaxLength(100)] public string Username { get; set; } = null!;
        [MaxLength(500)] public string? HashPassword { get; set; } = null!;
        [MaxLength(200)] public string? ProfilePicture { get; set; }
        [DefaultValue(false)] public bool PhoneIsConfirmed { get; set; } = false;
        [MaxLength(50)] public string? Phone { get; set; }
        public ICollection<OtpModel> Otps { get; set; } = [];
        public ICollection<RoleModel> Roles { get; set; } = [];

        public InstituteModel? Institute { get; set; }
        public StudentModel? Student { get; set; }
        public ProfessorModel? Professor { get; set; }




        public UserModel SetPassword(string password)
        {
            HashPassword = PasswordHash.Hash(password);
            return this;
        }

        public bool VerifyPassword(string password) => !string.IsNullOrWhiteSpace(HashPassword) && PasswordHash.Verify(password, HashPassword!);

        public List<Claim> GetClaims(params List<RoleModel> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, Username),
                new(ClaimTypes.NameIdentifier, Id.ToString())
            };
            if (Phone is not null) claims.Add(new(ClaimTypes.MobilePhone, Phone));
            claims.AddRange(roles.Select(Role => new Claim(ClaimTypes.Role, Role.Name)));
            return claims;
        }
        public List<RoleModel> GetRoles(AuthDbcontext dbContext) => [.. dbContext.Auth_Roles.Where(r => Roles.Contains(r))];
    }
    public class OtpModel
    {
        [Required] public string Otp { get; set; } = null!;
        [Required] public string OtpType { get; set; } = null!;
    }
}
