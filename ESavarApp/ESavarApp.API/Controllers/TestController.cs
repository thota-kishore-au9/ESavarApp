using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ESavarApp.API.Controllers
{
    [Route("api/test")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("null")]
        public IActionResult NullException()
        {
            string name = null;
            return Ok(name.Length);
        }

        [HttpGet("unauthorized")]
        public IActionResult unauthorized()
        {
            throw new UnauthorizedAccessException();
        }

        [HttpGet("notfound")]
        public IActionResult NotFoundException()
        {
            throw new KeyNotFoundException();
        }

        [HttpGet("sql")]
        public IActionResult SqlException()
        {
            throw new Exception("Simulated SQL exception");
        }
    }
}
