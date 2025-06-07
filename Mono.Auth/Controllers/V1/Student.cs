using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mono.Auth.Controllers.V1
{
    [Route("api/auth/v1/[controller]")]
    [ApiController]
    public class Student : ControllerBase
    {
        [HttpPost]
        public IActionResult Register()
        {

        }
    }
}
