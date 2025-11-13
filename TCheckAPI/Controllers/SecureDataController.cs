using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TCheckAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SecureDataController : ControllerBase
    {
        [HttpGet("secrets")]
        public IActionResult GetSecret()
        {
            return Ok(new { data = "This is protected data!" });
        }
    }
}
