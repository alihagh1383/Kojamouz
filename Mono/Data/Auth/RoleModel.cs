using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Mono.Data.Auth
{
    public class RoleModel
    {
        [Key] public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
