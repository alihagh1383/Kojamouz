using System.ComponentModel.DataAnnotations;

namespace Mono.Auth.Data
{
    public class StudentModel
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        virtual public UserModel User { get; set; } = null!;
        public Guid UserId { get; set; }
        public string? Name { get; set; }
    }
}
