using Common.Event;
using Common.Type.Db;
using Confluent.Kafka;
using Micro.Auth.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Micro.Auth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserDbRepo userRepo, IProducer<string, UserRegisterEvent> producer) : ControllerBase
    {
        ////////////////////////////////////////////////////////////////////
        public IActionResult RegisterByUserAndPass(Username user, Password password)
        {
            userRepo.AddByPassword(user, password);
            producer.Produce("User", new Message<string, UserRegisterEvent>() { Key = "Rigester", Value = new UserRegisterEvent { Password = password, Username = user } });
            return Ok();
        }
        //public IActionResult RegisterByPhone()
        //{
        //    userRepo.AddByPhone();
        //}
        //public IActionResult CompleteRegisterByPhone()
        //{

        //}
        //////////////////////////////////////////////////////////////////////
        //public IActionResult LoginByUserAndPass()
        //{

        //}
        //public IActionResult LoginByPhoneAndPass()
        //{

        //}
        ////////////////////////////////////////////////////////////////////
    }
}
