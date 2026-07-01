using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FavoriteController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public FavoriteController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Eager load customer profile and product details
            var favorites = await _unitOfWork.Favorites.GetAllAsync(f => f.Product!, f => f.Profile!);
            return View(favorites);
        }
    }
}
