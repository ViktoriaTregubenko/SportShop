using Microsoft.AspNetCore.Mvc;
using SportShop.Models;
using SportShop.Models.ViewModels;
using SportShop.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using SportShop.Models.DTO;

namespace SportShop.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IReviewService _reviewService;

        public ProductsController(IProductService productService, IReviewService reviewService)
        {
            _productService = productService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Каталог", IsActive = true }
            };

            var products = await _productService.GetProducts();
            return View(products);
        }

public async Task<IActionResult> Details(int id)
{
    var product = await _productService.GetProductById(id);
    if (product == null) return NotFound();

    var reviews = _reviewService.GetReviewsForProduct(id);
    
    var model = new ProductDetailsViewModel
    {
        Product = product,
        Reviews = reviews,
        Review = new ReviewDto { ProductId = id }
    };

    return View(model);
}

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Каталог", Controller = "Products", Action = "Index" },
                new() { Text = "Создать товар", IsActive = true }
            };
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.AddProduct(product);
                TempData["SuccessMessage"] = "Товар успешно добавлен";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null) return NotFound();

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Каталог", Controller = "Products", Action = "Index" },
                new() { Text = "Редактирование", IsActive = true }
            };

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _productService.UpdateProduct(product);
                TempData["SuccessMessage"] = "Товар успешно обновлен";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProduct(id);
            TempData["SuccessMessage"] = "Товар успешно удален";
            return RedirectToAction(nameof(Index));
        }
    }
}