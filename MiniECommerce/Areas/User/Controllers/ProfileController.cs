using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.User.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
