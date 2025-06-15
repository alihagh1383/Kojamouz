using Common.Type.Db;
using System.ComponentModel.DataAnnotations;

namespace Micro.Auth.Models.DTO.Req
{
    public class RegisterByUserAndPassReq
    {
        [Required] public Username Username { get; set; } = null!;
        [Required] public Password Password { get; set; } = null!;
    }
}
