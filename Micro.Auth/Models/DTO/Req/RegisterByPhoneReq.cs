using Common.Type.Db;
using System.ComponentModel.DataAnnotations;

namespace Micro.Auth.Models.DTO.Req
{
    public class RegisterByPhoneReq
    {
        [Required] public Phone Phone { get; set; } = null!;
    }
}
