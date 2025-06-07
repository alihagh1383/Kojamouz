using Micro.Share;
using System;
using System.Collections.Generic;
using System.Text;

namespace Micro.Events.User
{
    public record RegisterEvent() : Event(nameof(User), nameof(RegisterEvent))
    {
        public Guid? Id { get; set; }
        public string? UserName { get; set; }
        public string? Phone { get; set; }
        public string? Password { get; set; }
    }
}
