using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.User.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
