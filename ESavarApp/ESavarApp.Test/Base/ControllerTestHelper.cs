using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.Test.Base
{
    public static class ControllerTestHelper
    {
        public static void AssertOk(IActionResult result)
        => Assert.IsType<OkObjectResult>(result);

        public static void AssertNotFound(IActionResult result)
            => Assert.IsType<NotFoundResult>(result);

        public static void AssertBadRequest(IActionResult result)
            => Assert.IsType<BadRequestObjectResult>(result);
    }
}
