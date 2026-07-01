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
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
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

            // Find orders for this customer profile, eager-loading related Product details
            var orders = await _unitOfWork.Orders.FindAsync(o => o.ProfileId == profile.Id, o => o.Product!);
            var ordered = orders.OrderByDescending(o => o.OrderDate).ToList();

            return View(ordered);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, int quantity)
        {
            if (productId <= 0 || quantity <= 0)
            {
                TempData["ErrorMessage"] = "Invalid product selection or quantity.";
                return RedirectToAction("Index", "Product");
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

            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            if (!product.IsActive)
            {
                TempData["ErrorMessage"] = "This product is no longer active.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            if (product.Stock < quantity)
            {
                TempData["ErrorMessage"] = $"Sorry, only {product.Stock} units of this product are in stock.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            // Transaction: decrement stock and insert order record
            product.Stock -= quantity;
            _unitOfWork.Products.Update(product);

            var order = new Order
            {
                ProfileId = profile.Id,
                ProductId = productId,
                Quantity = quantity,
                OrderDate = DateTime.Now
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveAsync();

            TempData["SuccessMessage"] = $"Thank you! Your order for {quantity}x {product.Name} has been placed successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
