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
    public class Institute(AuthDbcontext instituteDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [Authorize]
        [HttpPost("Register")]
        [ProducesResponseType(StatusCodes.Status201Created, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Data Not Valid")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Have Institute")]
        [EndpointSummary(nameof(Register))]
        public IActionResult Register(InstituteRegister institute)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Auth_Institute.Any(p => p.UserId == guid)) return Forbid();
            if (!instituteDbContext.Datas.First().LocationRanges.Any(p => p == institute.LocationsRange)) return NotFound("Location Not Found");
            var e = mapper.Map<Events.Institute.Register>(institute);
            e.UserId = guid;
            bus.AddEvent(e);
            return Created();
        }
        [Authorize]
        [HttpPost("Upload")]
        [ProducesResponseType(StatusCodes.Status201Created, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [EndpointSummary(nameof(Upload))]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Auth_Institute.FirstOrDefault(p => p.UserId == guid) is not { } I) return Forbid();
            var fileId = Guid.CreateVersion7();
            var systemfile = System.IO.File.OpenWrite(Path.Combine(Global.InstituteFiles, fileId.ToString()));
            await file.CopyToAsync(systemfile);
            await systemfile.FlushAsync();
            systemfile.Close();
            bus.AddEvent(new Events.Institute.UploadFile() { FileId = fileId, InstituteId = I.Id });
            return Created();
        }
        [Authorize]
        [HttpGet("")]
        [ProducesResponseType(typeof(InstituteGetMe), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [EndpointSummary(nameof(GetMe))]
        public IActionResult GetMe()
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Auth_Institute.FirstOrDefault(p => p.UserId == guid) is not { } I) return Forbid();
            return Ok(mapper.Map<InstituteGetMe>(I));
        }
    }
}