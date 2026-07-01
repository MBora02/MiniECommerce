using Microsoft.AspNetCore.Mvc;
using MiniECommerce.Data.Interfaces;
using System.Threading.Tasks;

namespace MiniECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Eager load customer profile and product
            var orders = await _unitOfWork.Orders.GetAllAsync(o => o.Product!, o => o.Profile!);
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var order = await _unitOfWork.Orders.GetByIdAsync(id, o => o.Product!, o => o.Profile!);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
