using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "Admin,User")]
    public class FavoriteController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profiles = await _unitOfWork.Profiles.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();
            if (profile == null)
            {
                return NotFound("Profile not found.");
            }

            // Fetch user favorites eager-loading products
            var favorites = await _unitOfWork.Favorites.FindAsync(f => f.ProfileId == profile.Id, f => f.Product!);
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest();
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profiles = await _unitOfWork.Profiles.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();
            if (profile == null)
            {
                return NotFound("Profile not found.");
            }

            var existing = await _unitOfWork.Favorites.FindAsync(f => f.ProfileId == profile.Id && f.ProductId == productId);
            if (!existing.Any())
            {
                var favorite = new Favorite
                {
                    ProfileId = profile.Id,
                    ProductId = productId,
                    FavoriteDate = DateTime.Now
                };

                await _unitOfWork.Favorites.AddAsync(favorite);
                await _unitOfWork.SaveAsync();
            }

            // Redirect back to product details page
            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest();
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profiles = await _unitOfWork.Profiles.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();
            if (profile == null)
            {
                return NotFound("Profile not found.");
            }

            var existing = await _unitOfWork.Favorites.FindAsync(f => f.ProfileId == profile.Id && f.ProductId == productId);
            var favorite = existing.FirstOrDefault();
            if (favorite != null)
            {
                _unitOfWork.Favorites.Delete(favorite);
                await _unitOfWork.SaveAsync();
            }

            // Dynamically check referer to redirect cleanly (either back to catalog details, or back to favorites index)
            string? referer = Request.Headers.Referer;
            if (referer != null && referer.Contains("/Favorite"))
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction("Details", "Product", new { id = productId });
        }
    }
}
