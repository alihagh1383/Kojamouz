using AutoMapper;
using Confluent.Kafka;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.Data.Auth.Db;
using Mono.DTO.Auth.V1;
using Mono.Events.SMS;
using Mono.Events.User;
using Mono.Share.Kafka;
using MrX.Web.Auth;
using System.ComponentModel.DataAnnotations;

namespace Mono.Controllers.Auth.V1
{
    [Route("api/auth/v1/[controller]")]
    [ApiController]
    public class Login(AuthDbcontext authDbcontext, EventBus bus, IMapper mapper) : ControllerBase
    {

        [HttpGet("{Username}/{Password}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Username Not Found")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "User Not Have Password")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Worng Password")]
        [EndpointSummary(nameof(ByUsernameAndPassword))]
        public IActionResult ByUsernameAndPassword(string Username, string Password)
        {
            Username = Username.ToLower();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Username == Username);
            if (user == null) return NotFound();
            if (string.IsNullOrWhiteSpace(user.HashPassword)) return BadRequest();
            if (!user.VerifyPassword(Password)) return Forbid();
            var token = Jwt.GenerateJwtToken(user.GetClaims(user.GetRoles(authDbcontext)));
            return Ok(token);
        }
        [HttpGet("{Phone}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Phone Not Found")]
        [EndpointSummary(nameof(SendOtpToPhone))]
        public IActionResult SendOtpToPhone(string Phone)
        {
            Phone = Phone.ToLower();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Phone == Phone);
            if (user == null) return NotFound();
            var otp = new SendOtp()
            {
                Phone = user.Phone!,
                Otp = MrX.Web.Security.Random.String(6),
                UserId = user.Id,
            };
            bus.AddEvent(otp);
            user.Otps.Add(new Data.Auth.OtpModel { Otp = otp.Otp, OtpType = "Phone" });
            authDbcontext.Auth_Users.Update(user);
            authDbcontext.SaveChanges();
            return Ok();
        }


        [HttpPost("")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK, Description = "Ok")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Phone Not Found")]
        [ProducesResponseType(StatusCodes.Status403Forbidden, Description = "Otp Was Wrong")]
        [EndpointSummary(nameof(ConfiermPhoneOtp))]
        public IActionResult ConfiermPhoneOtp([FromForm] LoginConfiermPhoneOtp Request)
        {
            Request.Phone = Request.Phone.ToLower();
            var user = authDbcontext.Auth_Users.FirstOrDefault(p => p.Phone == Request.Phone);
            if (user == null) return NotFound();
            var otp = user.Otps.FirstOrDefault(p => p.Otp == Request.Otp && p.OtpType == "Phone");
            if (otp == null) return Forbid();
            user.Otps.Remove(otp);
            authDbcontext.Auth_Users.Update(user);
            authDbcontext.SaveChanges();
            bus.AddEvent(mapper.Map<PhoneConfierm>(user));
            var token = Jwt.GenerateJwtToken(user.GetClaims(user.GetRoles(authDbcontext)));
            return Ok(token);
        }
    }
}
