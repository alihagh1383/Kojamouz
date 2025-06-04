using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mono.Bill.Data.Db;
using Mono.Bill.DTO;
using Mono.Share.Kafka;

namespace Mono.Bill.Controllers.V1
{
    [Route("api/bill/V1/[controller]")]
    [ApiController]
    public class ShoppingCard(BillDbContext billDbContext, EventBus bus, IMapper mapper) : ControllerBase
    {
        [HttpGet("{Id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "CardId Not For User Or User Not Login")]
        [ProducesResponseType(typeof(ShoppingCardGet), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(Get))]
        public ActionResult Get(Guid Id)
        {
            var c = billDbContext.Bill_ShoppingCards.FirstOrDefault(p => p.Id == Id);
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
            _ = Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out Guid id);
            var c = new Events.ShoppingCard.New() { Id = Guid.CreateVersion7() };
            if (id != Guid.Empty) c.UserId = id;
            bus.AddEvent(c);
            return Ok(c.Id);
        }
        [Authorize]
        [HttpPost("{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Card Have User")]
        [EndpointSummary(nameof(AddToUser))]
        [EndpointDescription("Auth With Jwt")]
        public ActionResult AddToUser(Guid Id)
        {
            var c = billDbContext.Bill_ShoppingCards.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            if (c.UserId != null) return Forbid();
            if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
            bus.AddEvent(new Events.ShoppingCard.AddToUser() { Id = c.Id, UserId = id });
            return Ok();
        }
        [HttpPost("{CardId}/AddCourse/{CourseId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist Or CourseId")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Card Have Other User")]
        [EndpointSummary(nameof(AddToUser))]
        [EndpointDescription("Auth With Jwt")]
        public ActionResult AddCourse(Guid CardId, Guid CourseId)
        {
            var c = billDbContext.Bill_ShoppingCards.FirstOrDefault(p => p.Id == CardId);
            if (c == null) return NotFound();
            if (c.UserId != null)
            {
                if (!User.Identity?.IsAuthenticated ?? false) return Forbid();
                if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
                if (id != c.UserId) return Forbid();
            }
            if (!billDbContext.Bill_Courses.Any(p => p.Id == CourseId)) return NotFound();
            bus.AddEvent(new Events.ShoppingCard.AddCourse() { CardId = CardId, CourseId = CourseId });
            return Ok();
        }
        [Authorize]
        [HttpGet("{Id}/Pay")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "CardId Not Exist")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "CardId Not For User Or User Not Login")]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity, Description = "Wallet Balnce Not Good")]
        [ProducesResponseType(typeof(ShoppingCardGet), StatusCodes.Status200OK, Description = "Ok")]
        [EndpointSummary(nameof(Pay))]
        public ActionResult Pay(Guid Id)
        {
            var c = billDbContext.Bill_ShoppingCards.FirstOrDefault(p => p.Id == Id);
            if (c == null) return NotFound();
            if (!Guid.TryParse(User.Claims.FirstOrDefault(p => p.Type == Global.JWTIdClaimType)?.Value ?? "", out var id)) return Forbid();
            if (c.UserId == null)
                bus.AddEvent(new Events.ShoppingCard.AddToUser() { Id = c.Id, UserId = id });
            if (id != c.UserId) return Forbid();
            var w = billDbContext.Bill_Wallets.First(p => p.UserId == id);
            var corses = billDbContext.Bill_Courses.Where(p => c.Courses.Contains(p.Id));
            if (w.Balance < corses.Sum(p => p.Price <= 5_000_000_0 ? p.Price * (decimal)0.07 : p.Price * (decimal)0.05)) return UnprocessableEntity();
            c.IsLocked = true;
            billDbContext.Bill_ShoppingCards.Update(c);
            billDbContext.SaveChanges();
            foreach (var p in corses)
                bus.AddEvent(new Events.Course.PreBuy()
                {
                    UserID = id,
                    CourseId = p.Id,
                    Price = p.Price <= 5_000_000_0 ? p.Price * (decimal)0.07 : p.Price * (decimal)0.05,
                });
            return Ok();

        }
    }
}
