using Common.Type.Db;
using System.ComponentModel.DataAnnotations;

namespace Micro.Auth.Models.DTO.Req
{
    public class LoginByPhoneAndPassReq
    {
        [Required] public Phone Phone { get; set; } = null!;
        [Required] public Password Password { get; set; } = null!;
    }
}
