using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Auth.Db;
using Mono.DTO.Auth.V1;
using Mono.Share.Kafka;
using System.Security.Claims;

namespace Mono.Controllers.Auth.V1
{
    [Route("api/auth/v1/[controller]")]
    [ApiController]
    public class User(AuthDbcontext authDbcontext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [Authorize]
        [HttpGet("")]
        [ProducesResponseType(typeof(UserGetMeResponse), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Jwt Token Data Not Valid")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "User From Jwt Not Found")]
        [EndpointSummary(nameof(GetMe))]
        public IActionResult GetMe()
        {
            var Id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == ClaimTypes.NameIdentifier)?.Value;
            if (Id == null || !Guid.TryParse(Id, out var guid)) return Forbid();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Id == guid);
            if (user == null) return NotFound();
            var res = mapper.Map<UserGetMeResponse>(user);
            res.Roles = user.GetRoles(authDbcontext).Select(p => p.Name).ToList();
            return Ok(res);
        }
    }
}
