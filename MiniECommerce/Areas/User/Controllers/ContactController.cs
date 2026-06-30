using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.User.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
