using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AnnouncementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AnnouncementController> _logger;

        public AnnouncementController(IUnitOfWork unitOfWork, ILogger<AnnouncementController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var announcements = await _unitOfWork.Announcements.GetAllAsync();
            return View(announcements);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Announcement announcement)
        {
            if (ModelState.IsValid)
            {
                announcement.PublishDate = DateTime.Now;
                await _unitOfWork.Announcements.AddAsync(announcement);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Announcement '{Title}' published successfully.", announcement.Title);
                return RedirectToAction(nameof(Index));
            }

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    _logger.LogWarning("Announcement validation failure - Property: {Property}, Error: {Error}", state.Key, error.ErrorMessage);
                }
            }

            return View(announcement);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var announcement = await _unitOfWork.Announcements.GetByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }

            return View(announcement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Announcement announcement)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Announcements.Update(announcement);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Announcement ID {Id} updated successfully.", announcement.Id);
                return RedirectToAction(nameof(Index));
            }

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    _logger.LogWarning("Announcement edit validation failure - Property: {Property}, Error: {Error}", state.Key, error.ErrorMessage);
                }
            }

            return View(announcement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var announcement = await _unitOfWork.Announcements.GetByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }

            _unitOfWork.Announcements.Delete(announcement);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Announcement ID {Id} deleted successfully.", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
