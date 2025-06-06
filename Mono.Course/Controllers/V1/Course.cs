using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mono.Course.Data.Db;
using Mono.Course.DTO;
using Mono.Share.Kafka;

namespace Mono.Course.Controllers.V1
{
    [Route("api/InstituteId/v1/[controller]")]
    [ApiController]
    public class Course(CourseDbContext instituteDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {

        [HttpGet("{Id}")]
        [ProducesResponseType(typeof(CourseGet), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Course Not Found")]
        [EndpointSummary(nameof(GetCourse))]
        public IActionResult GetCourse(Guid Id)
        {
            var c = instituteDbContext.Course_Courses.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            return Ok(mapper.Map<CourseGet>(c));
        }
        [HttpGet]
        [ProducesResponseType(typeof(List<CourseGet>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(SearchCourse))]
        public IActionResult SearchCourse(int page = 0, int count = 50, string? search = null, Guid? InstituteId = null)
        {
            var list = instituteDbContext.Course_Courses.AsQueryable();
            if (InstituteId is not null) list = list.Where(p => p.InstituteId == InstituteId);
            if (!string.IsNullOrWhiteSpace(search)) list = list.Where(p => p.Name.Contains(search) || (p.Description ?? "").Contains(search));
            return Ok(list.Skip(page * count).Take(count));
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have InstituteId")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Post Data Not Valid")]
        [EndpointSummary(nameof(AddCourse))]
        public IActionResult AddCourse(CourseAdd course)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Course_Institutes.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            ModelState.ClearValidationState(nameof(course));
            if (!instituteDbContext.Course_Courses.Any(p => p.Id == course.Category)) ModelState.TryAddModelException(nameof(course), new("CategoryId Not Exist"));
            if (!instituteDbContext.Course_Professors.Any(p => p.Id == course.Professors)) ModelState.TryAddModelException(nameof(course), new("Institute_Professors Not Exist"));
            if (!instituteDbContext.Course_LocationRanges.Any(p => p.Id == course.LocationRange)) ModelState.TryAddModelException(nameof(course), new("LocationRangeId Not Exist"));
            if (!TryValidateModel(course, nameof(course))) return BadRequest(ModelState);
            course.Institute = I.Id;
            bus.AddEvent(mapper.Map<Events.Course.Add>(course));
            return Created();
        }
        [HttpPost("{Id}")]
        [ProducesResponseType(StatusCodes.Status202Accepted, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized, Description = "Not CardId In JWT Token")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "User Registered And Not Have InstituteId")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Post Data Not Valid")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Course Not Exist Or Not For This InstituteId")]
        [EndpointSummary(nameof(EditCourse))]
        public IActionResult EditCourse(Guid Id, CourseEdit course)
        {
            var id = HttpContext.User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value;
            if (id == null) return Unauthorized();
            if (!Guid.TryParse(id, out Guid guid)) return Unauthorized();
            if (instituteDbContext.Course_Institutes.FirstOrDefault(p => p.UserId == guid) is not { Veryify: true } I) return Forbid();
            if (!instituteDbContext.Course_Categories.Any(p => p.Id == course.Category)) ModelState.TryAddModelException(nameof(course), new("CategoryId Not Exist"));
            if (!instituteDbContext.Course_Professors.Any(p => p.Id == course.Professors)) ModelState.TryAddModelException(nameof(course), new("Institute_Professors Not Exist"));
            if (!instituteDbContext.Course_LocationRanges.Any(p => p.Id == course.LocationRange)) ModelState.TryAddModelException(nameof(course), new("LocationRangeId Not Exist"));
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (instituteDbContext.Course_Courses.FirstOrDefault(p => p.Id == Id) is not { } C || C.InstituteId != I.Id) return NotFound();
            var ev = mapper.Map<Events.Course.Edit>(course);
            ev.Id = Id;
            bus.AddEvent(ev);
            return Accepted();
        }

    }
}
