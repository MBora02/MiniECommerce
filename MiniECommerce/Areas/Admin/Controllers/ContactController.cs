using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.Admin.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
