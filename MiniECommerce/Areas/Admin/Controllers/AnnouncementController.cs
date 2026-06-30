using Microsoft.AspNetCore.Mvc;

namespace MiniECommerce.Areas.Admin.Controllers
{
    public class AnnouncementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
