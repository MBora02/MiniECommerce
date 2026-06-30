using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.Admin.Controllers
{
    public class FavoriteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
