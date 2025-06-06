using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Mono.Course.Data.Db;
using Mono.Course.DTO;

namespace Mono.Course.Controllers.V1
{
    [Route("api/InstituteId/v1/[controller]")]
    [ApiController]
    public class Category(CourseDbContext context) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<CategoryGetList>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(GetList))]
        public IActionResult GetList()
        {
            return Ok(context.Course_Categories
                .Where(c => c.Parent == null).ToList()
                .Select(c => new CategoryGetList
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    Children = GetChildren(c.Id)
                }).ToList());

        }
        // متد بازگشتی برای یافتن زیرمجموعه‌ها
        private List<CategoryGetList> GetChildren(Guid parentId)
        {
            return context.Course_Categories.Where(c => c.Parent == parentId).ToList()
                .Select(c => new CategoryGetList
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    Children = GetChildren(c.Id)
                }).ToList();
        }
    }
}
