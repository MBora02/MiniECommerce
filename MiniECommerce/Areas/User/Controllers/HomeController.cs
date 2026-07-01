using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var announcements = await _unitOfWork.Announcements.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync(p => p.Category!);

            var viewModel = new UserHomeViewModel
            {
                Announcements = announcements.OrderByDescending(a => a.PublishDate).Take(3).ToList(),
                FeaturedProducts = products.Where(p => p.IsActive && p.Stock > 0).OrderByDescending(p => p.CreatedDate).Take(6).ToList()
            };

            return View(viewModel);
        }
    }
}
