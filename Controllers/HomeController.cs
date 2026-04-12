using Microsoft.AspNetCore.Mvc;

namespace FirstWebApi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
