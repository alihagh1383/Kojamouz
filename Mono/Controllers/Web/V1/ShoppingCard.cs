using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Web.Db;
using Mono.DTO.Web;
using Mono.Share.Kafka;

namespace Mono.Controllers.Web.V1
{
    [Route("api/Web/V1/[controller]")]
    [ApiController]
    public class ShoppingCard(WebDbContext webDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [HttpGet("{CardId}")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "CardId Not For User Or User Not Login")]
        [ProducesResponseType(typeof(ShoppingCardGet), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(Get))]
        public ActionResult Get(Guid Id)
        {
            var c = webDbContext.Web_ShoppingCards.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            if (c.UserId != null)
            {
                if (!User.Identity?.IsAuthenticated ?? false) return Forbid();
                if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
                if (id != c.UserId) return Forbid();
            }
            return Ok(mapper.Map<ShoppingCardGet>(c));
        }
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(New))]
        public ActionResult New()
        {
            Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out Guid id);
            var c = new Events.ShoppingCard.New() { Id = Guid.CreateVersion7() };
            if (id != Guid.Empty) c.UserId = id;
            bus.AddEvent(c);
            return Ok(c.Id);
        }
        [Authorize]
        [HttpPost("{CardId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Card Have User")]
        [EndpointSummary(nameof(AddToUser))]
        [EndpointDescription("Auth With Jwt")]
        public ActionResult AddToUser(Guid Id)
        {
            var c = webDbContext.Web_ShoppingCards.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            if (c.UserId != null) return Forbid();
            if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
            bus.AddEvent(new Events.ShoppingCard.AddToUser() { Id = c.Id, UserId = id });
            return Ok();
        }
        [HttpPost("{CardId}/AddCourse/{CourseId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist Or CourseId")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Card Have User")]
        [EndpointSummary(nameof(AddToUser))]
        [EndpointDescription("Auth With Jwt")]
        public ActionResult AddCourse(Guid CardId, Guid CourseId)
        {
            var c = webDbContext.Web_ShoppingCards.FirstOrDefault(p => p.Id == CardId);
            if (c == null) return NotFound();
            if (c.UserId != null)
            {
                if (!User.Identity?.IsAuthenticated ?? false) return Forbid();
                if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
                if (id != c.UserId) return Forbid();
            }
            if (!webDbContext.Web_Courses.Any(p => p.Id == CourseId)) return NotFound();
            bus.AddEvent(new Events.ShoppingCard.AddCourse() { CardId = CardId, CourseId = CourseId });
            return Ok();
        }

    }
}
