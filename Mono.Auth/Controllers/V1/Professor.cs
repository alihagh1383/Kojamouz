using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.Auth.Data.Db;
using Mono.Auth.DTO.V1;
using Mono.Share.Kafka;

namespace Mono.Auth.Controllers.V1
{
    [Route("api/Institute/v1/[controller]")]
    [ApiController]
    public class Professor(AuthDbcontext AuthDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = Global.InstituteRoule)]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not Id In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Send Data Not Valid")]
        [EndpointSummary(nameof(Add))]
        public IActionResult Add(ProfessorAdd professor)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (AuthDbContext.Auth_Institute.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var pae = mapper.Map<Events.Professor.Add>(professor);
            pae.UserId = professor.UserId;
            pae.InstituteID = I.Id;
            bus.AddEvent(pae);
            return Ok();
        }
        [HttpGet]
        [Authorize(Roles = Global.InstituteRoule)]
        [ProducesResponseType(typeof(List<ProfessorGet>), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not Id In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [EndpointSummary(nameof(List))]
        public IActionResult List()
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (AuthDbContext.Auth_Institute.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            var ps = AuthDbContext.Auth_Professor.Where(p => p.InstituteId == I.Id);
            return Ok(mapper.Map<List<ProfessorGet>>(ps));
        }
        [HttpGet("{Id}")]
        [Authorize(Roles = Global.InstituteRoule)]
        [ProducesResponseType(typeof(List<ProfessorGet>), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not Id In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Professor Not Exist Or Not For Institute")]
        [EndpointSummary(nameof(Get))]
        public IActionResult Get(Guid Id)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            var ps = AuthDbContext.Auth_Professor.FirstOrDefault(p => Id == p.Id);
            if (ps == null) return NotFound();
            if (ps.InstituteId!= (Id)) return Forbid();
            return Ok(mapper.Map<ProfessorGet>(ps));
        }



    }
}
