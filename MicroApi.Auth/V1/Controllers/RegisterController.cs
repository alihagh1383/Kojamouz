using AutoMapper;
using Micro.Events.User;
using Micro.Methods.Class;
using MicroApi.Auth.V1.Db;
using MicroApi.Auth.V1.DbModels;
using MicroApi.Auth.V1.Dto.Register;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MongoDB.Driver.Linq;
using MrX.Web.Security;
using System.Threading.Tasks;

namespace MicroApi.Auth.V1.Controllers
{
    [Route("V1/[controller]")]
    [ApiController]
    public class RegisterController(MongoDbContext dbContext, IMapper mapper, EventBus bus) : ControllerBase
    {
        [HttpPost]
        [
            ProducesResponseType<ModelStateDictionary>(StatusCodes.Status400BadRequest, Description = "Bad Request"),
            ProducesResponseType<string>(StatusCodes.Status406NotAcceptable, Description = "Username Exist"),
            ProducesResponseType<Dto.Register.ByUsernameAndPasswordRes>(StatusCodes.Status200OK, "User Add")
            ]
        public async Task<IActionResult> ByUsernameAndPassword(ByUsernameAndPasswordReq req, CancellationToken cancellation)
        {
            if (ModelState.IsValid) return BadRequest(ModelState);
            req.Username = req.Username!.ToLower();
            if (await dbContext.Auth_Users.AnyAsync(p => p.Username == req.Username, cancellation)) return StatusCode(StatusCodes.Status406NotAcceptable, "Username Exist");
            //var user = (await dbContext.AddAsync(new UserModel { Id = Guid.CreateVersion7(), Username = req.Username, HashPassword = PasswordHash.Hash(req.Password!) }, cancellation)).Entity;
            //await dbContext.SaveChangesAsync(cancellation);
            var @event = mapper.Map<RegisterEvent>(req);
            bus.AddEvent(@event);
            return Ok(mapper.Map<Dto.Register.ByUsernameAndPasswordRes>(@event));
        }
    }
}
