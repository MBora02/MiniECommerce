using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
