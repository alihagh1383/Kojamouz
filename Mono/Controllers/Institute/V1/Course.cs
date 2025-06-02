using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Institute.Db;
using Mono.DTO.Institute;
using Mono.Share.Kafka;

namespace Mono.Controllers.Institute.V1
{
    [Route("api/Institute/v1/[controller]")]
    [ApiController]
    public class Course(InstituteDbContext instituteDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {

        [HttpGet("{CardId}")]
        [ProducesResponseType(typeof(CourseGet), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Course Not Found")]
        [EndpointSummary(nameof(GetCourse))]
        public IActionResult GetCourse(Guid Id)
        {
            var c = instituteDbContext.Institute_Courses.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            return Ok(mapper.Map<CourseGet>(c));
        }
        [HttpGet]
        [ProducesResponseType(typeof(List<CourseGet>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(SearchCourse))]
        public IActionResult SearchCourse(int page = 0, int count = 50, string? search = null, Guid? InstituteId = null)
        {
            var list = instituteDbContext.Institute_Courses.AsQueryable();
            if (InstituteId is not null) list = list.Where(p => p.Institute == InstituteId);
            if (!string.IsNullOrWhiteSpace(search)) list = list.Where(p => p.Name.Contains(search) || ((p.Description ?? "").Contains(search)));
            return Ok(list.Skip(page * count).Take(count));
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Post Data Not Valid")]
        [EndpointSummary(nameof(AddCourse))]
        public IActionResult AddCourse(CourseAdd course)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Institute_Institutes.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            ModelState.ClearValidationState(nameof(course));
            if (!instituteDbContext.Institute_Categories.Any(p => p.Id == course.Category)) ModelState.TryAddModelException(nameof(course), new("Category Not Exist"));
            if (!instituteDbContext.Institute_Professors.Any(p => p.Id == course.Professors)) ModelState.TryAddModelException(nameof(course), new("Institute_Professors Not Exist"));
            if (!instituteDbContext.Institute_LocationRanges.Any(p => p.Id == course.LocationRange)) ModelState.TryAddModelException(nameof(course), new("LocationRange Not Exist"));
            if (!TryValidateModel(course, nameof(course))) return BadRequest(ModelState);
            bus.AddEvent(mapper.Map<Events.Course.Add>(course));
            return Created();
        }
        [HttpPost("{Id}")]
        [ProducesResponseType(StatusCodes.Status202Accepted, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have Institute")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Post Data Not Valid")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Course Not Exist Or Not For This Institute")]
        [EndpointSummary(nameof(EditCourse))]
        public IActionResult EditCourse(Guid Id, CourseEdit course)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Institute_Institutes.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            if (!instituteDbContext.Institute_Categories.Any(p => p.Id == course.Category)) ModelState.TryAddModelException(nameof(course), new("Category Not Exist"));
            if (!instituteDbContext.Institute_Professors.Any(p => p.Id == course.Professors)) ModelState.TryAddModelException(nameof(course), new("Institute_Professors Not Exist"));
            if (!instituteDbContext.Institute_LocationRanges.Any(p => p.Id == course.LocationRange)) ModelState.TryAddModelException(nameof(course), new("LocationRange Not Exist"));
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (instituteDbContext.Institute_Courses.FirstOrDefault(p => p.Id == Id) is not { } C || C.Institute != I.Id) return NotFound();
            var ev = mapper.Map<Events.Course.Edit>(course);
            ev.Id = Id;
            bus.AddEvent(ev);
            return Accepted();
        }

    }
}
