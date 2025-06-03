using System.ComponentModel.DataAnnotations;

namespace Mono.Auth.Data
{
    public class RoleModel
    {
        [Key] public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
