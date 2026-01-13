using Microsoft.AspNetCore.Mvc;

namespace Simulyasiya2.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detail()
        {
            return View();
        }
    }
}
