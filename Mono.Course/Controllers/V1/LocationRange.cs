using Microsoft.AspNetCore.Mvc;
using Mono.Course.Data.Db;
using Mono.Course.DTO;

namespace Mono.Course.Controllers.V1
{
    [Route("api/InstituteId/v1/[controller]")]
    [ApiController]
    public class LocationRange(CourseDbContext context) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<LocationRangeGetList>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(GetList))]
        public IActionResult GetList()
        {
            return Ok(context.Course_LocationRanges
                .Where(c => c.Parent == null).ToList()
                .Select(c => new LocationRangeGetList
                {
                    Id = c.Id,
                    Name = c.Name,
                    Children = GetChildren(c.Id)
                }).ToList());

        }
        // متد بازگشتی برای یافتن زیرمجموعه‌ها
        private List<LocationRangeGetList> GetChildren(Guid parentId)
        {
            return context.Course_LocationRanges.Where(c => c.Parent == parentId).ToList()
                .Select(c => new LocationRangeGetList
                {
                    Id = c.Id,
                    Name = c.Name,
                    Children = GetChildren(c.Id)
                }).ToList();
        }
    }
}
