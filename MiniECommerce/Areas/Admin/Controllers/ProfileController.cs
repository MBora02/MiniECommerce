using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.Models;
using MiniECommerce.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProfileController(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _hostEnvironment = hostEnvironment;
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

            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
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

            var viewModel = new ProfileEditViewModel
            {
                FullName = profile.FullName,
                PhoneNumber = profile.PhoneNumber,
                Address = profile.Address,
                ImageUrl = profile.ImageUrl
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileEditViewModel model)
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

            if (ModelState.IsValid)
            {
                profile.FullName = model.FullName;
                profile.PhoneNumber = model.PhoneNumber;
                profile.Address = model.Address;

                if (model.ImageFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(model.ImageFile.FileName);
                    string uploadFolder = Path.Combine(wwwRootPath, "uploads", "profiles");

                    // Ensure target folder exists
                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(profile.ImageUrl))
                    {
                        string oldPicPath = Path.Combine(wwwRootPath, profile.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPicPath))
                        {
                            System.IO.File.Delete(oldPicPath);
                        }
                    }

                    string relativePath = Path.Combine("uploads", "profiles", fileName + extension);
                    string absolutePath = Path.Combine(wwwRootPath, relativePath);

                    using (var fileStream = new FileStream(absolutePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    profile.ImageUrl = "/" + relativePath.Replace('\\', '/');
                }

                _unitOfWork.Profiles.Update(profile);
                await _unitOfWork.SaveAsync();
                return RedirectToAction(nameof(Index));
            }

            model.ImageUrl = profile.ImageUrl;
            return View(model);
        }
    }
}
