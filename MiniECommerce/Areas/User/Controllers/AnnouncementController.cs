using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.User.Controllers
{
    [Area("User")]
    public class AnnouncementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnnouncementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var announcements = await _unitOfWork.Announcements.GetAllAsync();
            var sortedAnnouncements = announcements.OrderByDescending(a => a.PublishDate).ToList();
            return View(sortedAnnouncements);
        }
    }
}
