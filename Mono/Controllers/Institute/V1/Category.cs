using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Mono.Data.Institute.Db;
using Mono.DTO.Institute;
using System.Linq;
using System.Threading.Tasks;

namespace Mono.Controllers.Institute.V1
{
    [Route("api/Institute/v1/[controller]")]
    [ApiController]
    public class Category(InstituteDbContext context) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<CategoryGetList>), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(GetList))]
        public IActionResult GetList()
        {
            return Ok(context.Institute_Categories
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
            return context.Institute_Categories.Where(c => c.Parent == parentId).ToList()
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
