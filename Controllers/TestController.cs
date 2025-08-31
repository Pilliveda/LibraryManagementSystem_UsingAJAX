using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return Content("Test Page Works");
        }
    }
}
