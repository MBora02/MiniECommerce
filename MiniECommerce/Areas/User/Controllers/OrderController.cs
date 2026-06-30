using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.User.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
