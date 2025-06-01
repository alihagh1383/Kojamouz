using System.ComponentModel.DataAnnotations;

namespace Mono.Data.Institute
{
    public class CategoryModel
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public Guid? Parent { get; set; }
    }
}
