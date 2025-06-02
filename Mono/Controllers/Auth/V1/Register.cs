using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Auth.Db;
using Mono.Share.Kafka;
using MrX.Web.Auth;
using System.ComponentModel.DataAnnotations;

namespace Mono.Controllers.Auth.V1
{
    [Route("api/auth/v1/[controller]")]
    [ApiController]
    public class Register(AuthDbcontext authDbcontext, EventBus bus) : ControllerBase
    {
        [HttpGet("{Username}/{Password}")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status409Conflict, Description = "User Exist")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [EndpointSummary(nameof(ByUsernameAndPassword))]
        public IActionResult ByUsernameAndPassword([MinLength(8), MaxLength(50)] string Username, [MinLength(8), MaxLength(50), RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$")] string Password)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Username = Username.ToLower();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Username == Username);
            if (user != null) return Conflict();
            var ue = new Mono.Events.User.Register()
            {
                Id = Guid.CreateVersion7(),
                Username = Username,
                Password = Password
            };
            bus.AddEvent(ue);
            return Ok(ue.Id);
        }
        [HttpGet("{Phone}")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status409Conflict, Description = "User Exist")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [EndpointSummary(nameof(ByUsernameAndPhone))]
        public IActionResult ByUsernameAndPhone([Phone] string Phone)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Phone = Phone.ToLower();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Phone == Phone);
            if (user != null) return Conflict();
            var ue = new Mono.Events.User.Register()
            {
                Id = Guid.CreateVersion7(),
                Username = Phone,
                Phone = Phone
            };
            bus.AddEvent(ue);
            return Ok(ue.Id);
        }

    }
}
