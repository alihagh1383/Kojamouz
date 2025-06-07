using System.ComponentModel.DataAnnotations;

namespace MicroApi.Auth.V1.Dto.Register
{
    public class ByUsernameAndPasswordReq
    {
        [Required, Length(8, 50)] public string? Username { get; set; }
        /// <summary>
        /// Min Len 8
        /// Max Len 50
        /// Upercase Lowercase number #?!@$%^&*-
        /// </summary>
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$")]
        [Required, Length(8, 50)] public string? Password { get; set; }
    }
}
