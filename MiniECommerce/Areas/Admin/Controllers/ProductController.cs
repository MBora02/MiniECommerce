using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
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
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment, ILogger<ProductController> logger)
        {
            _unitOfWork = unitOfWork;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _unitOfWork.Products.GetAllAsync(p => p.Category!);
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            // Remove Category navigation validation if binding is trying to look up navigation links
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    Stock = model.Stock,
                    CategoryId = model.CategoryId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                if (model.ImageFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(model.ImageFile.FileName);
                    string uploadFolder = Path.Combine(wwwRootPath, "uploads", "products");

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    string relativePath = Path.Combine("uploads", "products", fileName + extension);
                    string absolutePath = Path.Combine(wwwRootPath, relativePath);

                    using (var fileStream = new FileStream(absolutePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = "/" + relativePath.Replace('\\', '/');
                }

                await _unitOfWork.Products.AddAsync(product);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Product '{Name}' created successfully.", product.Name);
                return RedirectToAction(nameof(Index));
            }

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    _logger.LogWarning("Product validation failure - Property: {Property}, Error: {Error}", state.Key, error.ErrorMessage);
                }
            }

            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var model = new ProductCreateViewModel
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            };

            ViewBag.ImageUrl = product.ImageUrl;
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCreateViewModel model)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Stock = model.Stock;
                product.CategoryId = model.CategoryId;

                if (model.ImageFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString();
                    string extension = Path.GetExtension(model.ImageFile.FileName);
                    string uploadFolder = Path.Combine(wwwRootPath, "uploads", "products");

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    if (!string.IsNullOrEmpty(product.ImageUrl))
                    {
                        string oldPicPath = Path.Combine(wwwRootPath, product.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPicPath))
                        {
                            System.IO.File.Delete(oldPicPath);
                        }
                    }

                    string relativePath = Path.Combine("uploads", "products", fileName + extension);
                    string absolutePath = Path.Combine(wwwRootPath, relativePath);

                    using (var fileStream = new FileStream(absolutePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = "/" + relativePath.Replace('\\', '/');
                }

                _unitOfWork.Products.Update(product);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Product ID {Id} updated successfully.", id);
                return RedirectToAction(nameof(Index));
            }

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    _logger.LogWarning("Product edit validation failure - Property: {Property}, Error: {Error}", state.Key, error.ErrorMessage);
                }
            }

            ViewBag.ImageUrl = product.ImageUrl;
            var categories = await _unitOfWork.Categories.GetAllAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string picPath = Path.Combine(_hostEnvironment.WebRootPath, product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(picPath))
                {
                    System.IO.File.Delete(picPath);
                }
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Product ID {Id} deleted successfully.", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
