using Microsoft.AspNetCore.Mvc;

namespace Excellent.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult education()
        {
            return View();
        }

        public IActionResult project()
        {
            return View();
        }


        public IActionResult references()
        {
            return View();
        }

    }
}
