using Common.Type.Db;
using System.ComponentModel.DataAnnotations;

namespace Micro.Auth.Models.DTO.Req
{
    public class CompleteRegisterByPhoneReq
    {
        [Required] public Phone Phone { get; set; } = null!;
        [Required] public string Otp { get; set; } = null!;
        [Required] public Password Password { get; set; } = null!;
        public Username? Username { get; set; }

    }
}
