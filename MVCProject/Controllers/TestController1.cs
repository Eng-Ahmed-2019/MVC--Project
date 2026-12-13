using Microsoft.AspNetCore.Mvc;

namespace MVCProject.Controllers
{
    public class TestController : Controller
    {
        public IActionResult MyView()
        {
            return View();
        }
    }
}