using Common.Type.Db;

namespace Micro.Auth.Models.DTO.Res
{
    public class GetProfileRes
    {
        public Username Username { get; set; } = null!;
        public Phone? Phone { get; set; }
        public Email? Email { get; set; }
        public ICollection<string> Roles { get; set; } = [];
    }
}
