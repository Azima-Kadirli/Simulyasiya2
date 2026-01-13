using Microsoft.AspNetCore.Mvc;

namespace Simulyasiya2.Areas.Admin.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
