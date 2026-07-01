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
    public class ContactController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ContactController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        [HttpGet]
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

            // Optional: load their previous messages
            var messages = await _unitOfWork.Contacts.FindAsync(c => c.ProfileId == profile.Id);
            ViewBag.PastMessages = messages.OrderByDescending(c => c.SentDate).ToList();

            return View(new Contact { ProfileId = profile.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(Contact model)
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

            // Override model binding for safety
            model.ProfileId = profile.Id;
            model.SentDate = DateTime.Now;

            // Remove validation block on Profile navigation property
            ModelState.Remove("Profile");

            if (ModelState.IsValid)
            {
                await _unitOfWork.Contacts.AddAsync(model);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Your support message has been sent successfully. Our team will review it shortly.";
                return RedirectToAction(nameof(Index));
            }

            var messages = await _unitOfWork.Contacts.FindAsync(c => c.ProfileId == profile.Id);
            ViewBag.PastMessages = messages.OrderByDescending(c => c.SentDate).ToList();
            return View("Index", model);
        }
    }
}
