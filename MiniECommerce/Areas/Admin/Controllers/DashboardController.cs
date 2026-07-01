using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using MiniECommerce.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var orders = await _unitOfWork.Orders.GetAllAsync(o => o.Product!, o => o.Profile!);
            var contacts = await _unitOfWork.Contacts.GetAllAsync(c => c.Profile!);

            var viewModel = new DashboardViewModel
            {
                TotalProducts = products.Count,
                TotalCategories = categories.Count,
                TotalOrders = orders.Count,
                TotalContacts = contacts.Count,
                LatestOrders = orders.OrderByDescending(o => o.OrderDate).Take(5).ToList(),
                LatestContacts = contacts.OrderByDescending(c => c.SentDate).Take(5).ToList()
            };

            return View(viewModel);
        }
    }
}
