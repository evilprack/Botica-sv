using Microsoft.AspNetCore.Mvc;

namespace wbds.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
