using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
