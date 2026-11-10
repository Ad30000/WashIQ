using Microsoft.AspNetCore.Mvc;

namespace Smart_X_system.Controllers
{
    public class NetworkTopologyController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Network Topology & Mesh Routing";

            return View();
        }
    }
}
