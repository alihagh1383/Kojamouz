using System.ComponentModel.DataAnnotations;

namespace MicroApi.Auth.V1.Dto.Register
{
    public class ByUsernameAndPasswordRes
    {
        [Required] public string? Username { get; set; }
        [Required] public Guid Id { get; set; }
    }
}
