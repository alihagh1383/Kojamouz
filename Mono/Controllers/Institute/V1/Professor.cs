using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Institute.Db;
using Mono.DTO.Institute;
using Mono.Share.Kafka;

namespace Mono.Controllers.Institute.V1
{
    [Route("api/Institute/v1/[controller]")]
    [ApiController]
    public class Professor(InstituteDbContext instituteDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = Global.InstituteRoule)]
        public IActionResult Add(ProfessorAdd professor)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Institute_Institutes.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            if (!ModelState.IsValid) return BadRequest(ModelState);

        }
    }
}
