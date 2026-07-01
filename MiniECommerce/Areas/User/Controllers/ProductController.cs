using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.User.Controllers
{
    [Area("User")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? categoryId = null)
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;

            var products = await _unitOfWork.Products.GetAllAsync(p => p.Category!);
            var activeProducts = products.Where(p => p.IsActive);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                activeProducts = activeProducts.Where(p => p.CategoryId == categoryId.Value);
                var selectedCategory = categories.FirstOrDefault(c => c.Id == categoryId.Value);
                ViewBag.CategoryName = selectedCategory?.Name;
            }

            return View(activeProducts.ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id, p => p.Category!);
            if (product == null || !product.IsActive)
            {
                return NotFound();
            }

            // Check if product is favorited by the logged in user
            bool isFavorite = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    var profiles = await _unitOfWork.Profiles.FindAsync(p => p.UserId == userId);
                    var profile = profiles.FirstOrDefault();
                    if (profile != null)
                    {
                        var favs = await _unitOfWork.Favorites.FindAsync(f => f.ProfileId == profile.Id && f.ProductId == id);
                        isFavorite = favs.Any();
                    }
                }
            }

            ViewBag.IsFavorite = isFavorite;
            return View(product);
        }
    }
}
