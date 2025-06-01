using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Institute.Db;
using Mono.DTO.Institute;

namespace Mono.Controllers.Institute.V1
{
    [Route("api/Institute/v1/[controller]")]
    [ApiController]
    public class LocationRange(InstituteDbContext context) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<LocationRangeGetList>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(GetList))]
        public IActionResult GetList()
        {
            return Ok(context.Institute_LocationRanges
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
            return context.Institute_LocationRanges.Where(c => c.Parent == parentId).ToList()
                .Select(c => new LocationRangeGetList
                {
                    Id = c.Id,
                    Name = c.Name,
                    Children = GetChildren(c.Id)
                }).ToList();
        }
    }
}
