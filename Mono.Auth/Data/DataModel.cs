using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Mono.Auth.Data
{
    public class DataModel
    {
        [Key] public int Id { get; set; }
        public ICollection<Guid> LocationRanges { get; set; } = [];
    }
}
