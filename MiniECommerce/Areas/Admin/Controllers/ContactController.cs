using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ContactController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Eager load sender profile
            var contacts = await _unitOfWork.Contacts.GetAllAsync(c => c.Profile!);
            return View(contacts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var contact = await _unitOfWork.Contacts.GetByIdAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            _unitOfWork.Contacts.Delete(contact);
            await _unitOfWork.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
