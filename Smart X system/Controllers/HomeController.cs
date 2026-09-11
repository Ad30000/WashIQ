using Microsoft.AspNetCore.Mvc;

namespace Smart_X_system.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
