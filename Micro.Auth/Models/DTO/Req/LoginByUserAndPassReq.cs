using Common.Type.Db;
using System.ComponentModel.DataAnnotations;

namespace Micro.Auth.Models.DTO.Req
{
    public class LoginByUserAndPassReq
    {
        [Required] public Username Username { get; set; } = null!;
        [Required] public Password Password { get; set; } = null!;
    }
}
