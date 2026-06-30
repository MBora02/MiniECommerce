using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.User.Controllers
{
    public class FavoriteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
