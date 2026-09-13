using Microsoft.AspNetCore.Mvc;

namespace Smart_X_system_API.Controllers
{
    public class ContextController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
