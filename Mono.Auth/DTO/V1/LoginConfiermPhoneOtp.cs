using System.ComponentModel.DataAnnotations;

namespace Mono.Auth.DTO.V1
{
    public class LoginConfiermPhoneOtp
    {
        [Required(AllowEmptyStrings = false), Phone] public string Phone { get; set; } = null!;
        [Required(AllowEmptyStrings = false)] public string Otp { get; set; } = null!;
    }
}
