using Common.Event;
using Common.Exception.Ex;
using Common.Share;
using Common.Type.Enum;
using Confluent.Kafka;
using Micro.Auth.Models.Db;
using Micro.Auth.Models.DTO.Req;
using Micro.Auth.Models.DTO.Res;
using Micro.Auth.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MrX.Web.Auth;
using System.Security.Claims;

namespace Micro.Auth.Controllers
{
    [Route("V1/[controller]")]
    [ApiController]
    public class UserController(IUserDbRepo userRepo, IProducer<string, object> producer) : ControllerBase
    {
        ////////////////////////////////////////////////////////////////////
        [HttpPost("Register/ByUsername")]
        [EndpointName(nameof(RegisterByUserAndPass))]
        [EndpointDescription("Not Auth")]
        public IActionResult RegisterByUserAndPass(RegisterByUserAndPassReq req)
        {
            userRepo.AddByPassword(req.Username, req.Password);
            producer.Produce(Global.UserTopic, new Message<string, object>() { Key = Global.UserRigestirKey, Value = new UserRegisterEvent { Password = req.Password, Username = req.Username } });
            return Created();
        }
        [HttpPost("Register/ByPhone")]
        [EndpointName(nameof(RegisterByPhone))]
        [EndpointDescription("Not Auth")]
        public IActionResult RegisterByPhone(RegisterByPhoneReq req)
        {
            userRepo.AddByPhone((string)req.Phone!, req.Phone);
            var otp = new Otp { OtpCode = MrX.Web.Security.Random.String(Global.OtpLen), OtpFor = Common.Type.Enum.OtpType.Phone };
            userRepo.AddOtp(req.Phone, otp);
            producer.Produce(Global.SMSTopic, new Message<string, object>() { Key = Global.SMSOTPKey, Value = new SendSmsOtp { Phone = req.Phone, Otp = otp.OtpCode } });
            return Accepted();
        }
        [HttpPost("Register/ByPhone/Compelete")]
        [EndpointName(nameof(CompleteRegisterByPhone))]
        [EndpointDescription("Not Auth")]
        public IActionResult CompleteRegisterByPhone(CompleteRegisterByPhoneReq req)
        {
            if (userRepo.GetByPhone(req.Phone) is not { } u) throw new PhoneNotExistEx();
            var otps = userRepo.GetUserOtps(u.Id);
            if (!otps.Any(p => p.OtpFor == Common.Type.Enum.OtpType.Phone && p.OtpCode == req.Otp)) throw new OtpNotFoundEx();
            userRepo.ClearOtps(u.Id, OtpType.Phone);
            userRepo.ChengePassById(u.Id, req.Password);
            if (req.Username is not null) userRepo.EditProf(u.Id, req.Username);
            producer.Produce(Global.UserTopic, new Message<string, object>() { Key = Global.UserRigestirKey, Value = new UserRegisterEvent { Password = req.Password, Phone = req.Phone } });
            return Created();
        }
        //////////////////////////////////////////////////////////////////////
        [HttpPost("Login/ByUsername")]
        [EndpointName(nameof(LoginByUserAndPass))]
        [EndpointDescription("Not Auth")]
        public IActionResult LoginByUserAndPass(LoginByUserAndPassReq req)
        {
            if (userRepo.GetByUsername(req.Username) is not { } u) throw new UsernameNotExistEx();
            if (u.Password is null) throw new PasswordLoginNotSetupEx();
            if (!u.Password.PasswordVerify(req.Password)) throw new PassowrdIsWorngEx();
            return Ok(Jwt.GenerateJwtToken(
                [
                    new (Global.JWTUserName , u.UserName),
                    new (Global.JWTPhone , (u.Phone is not null) ? u.Phone! : string.Empty),
                    new (Global.JWTEmail , (u.Email is not null) ? u.Email! : string.Empty),
                    ..u.Roles.Select(p=>new Claim(Global.JWTRole, p))
                ]));

        }
        [HttpPost("Login/ByPhone")]
        [EndpointName(nameof(LoginByPhoneAndPass))]
        [EndpointDescription("Not Auth")]
        public IActionResult LoginByPhoneAndPass(LoginByPhoneAndPassReq req)
        {
            if (userRepo.GetByPhone(req.Phone) is not { } u) throw new PhoneNotExistEx();
            if (u.Password is null) throw new PasswordLoginNotSetupEx();
            if (!u.Password.PasswordVerify(req.Password)) throw new PassowrdIsWorngEx();
            return Ok(Jwt.GenerateJwtToken(
                [
                    new (Global.JWTId , u.Id.ToString()),
                    new (Global.JWTUserName , u.UserName),
                    new (Global.JWTPhone , (u.Phone is not null) ? u.Phone! : string.Empty),
                    new (Global.JWTEmail , (u.Email is not null) ? u.Email! : string.Empty),
                    ..u.Roles.Select(p=>new Claim(Global.JWTRole, p))
                ]));
        }
        ////////////////////////////////////////////////////////////////////
        [Authorize]
        [HttpGet("Get")]
        [EndpointName(nameof(GetProfile))]
        [EndpointDescription("Jwt Auth")]
        public IActionResult GetProfile()
        {
            if (userRepo.GetById(Guid.Parse(User.Claims.First(p => p.Type == Global.JWTId).Value)) is not { } u) throw new UserIdNotExistEx();
            return Ok(new GetProfileRes { Email = u.Email, Phone = u.Phone, Username = u.UserName, Roles = u.Roles });
        }
        [Authorize]
        [HttpPost("Chenge")]
        [EndpointName(nameof(ChengeProfile))]
        [EndpointDescription("Jwt Auth")]
        public IActionResult ChengeProfile(ChengeProfileReq req)
        {
            userRepo.EditProf(Guid.Parse(User.Claims.First(p => p.Type == Global.JWTId).Value), req.Username, req.Email, req.Phone);
            return Ok();
        }
    }
}
