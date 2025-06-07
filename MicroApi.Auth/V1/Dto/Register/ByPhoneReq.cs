using System.ComponentModel.DataAnnotations;

namespace MicroApi.Auth.V1.Dto.Register
{
    public class ByPhoneReq
    {
        [Phone, Required(AllowEmptyStrings = false)] public string? Phone { get; set; }
    }
}
