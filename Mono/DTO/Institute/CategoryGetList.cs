using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;

namespace Mono.DTO.Institute
{
    public class CategoryGetList
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public List<CategoryGetList> Children { get; set; } = [];
    }
}
