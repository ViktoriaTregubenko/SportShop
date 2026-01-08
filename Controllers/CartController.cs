using Microsoft.AspNetCore.Mvc;
using SportShop.Models;
using SportShop.Services;

namespace SportShop.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;
        private readonly SportShopDbContext _context;

        public CartController(ICartService cartService, IProductService productService, SportShopDbContext context)
        {
            _cartService = cartService;
            _productService = productService;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Корзина", IsActive = true }
            };

            var cartItems = _cartService.GetCartItems();
            ViewBag.CartTotal = _cartService.GetCartTotal();
            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId)
        {
            var product = await _productService.GetProductById(productId);
            if (product != null && product.StockQuantity > 0)
            {
                _cartService.AddToCart(product);
                TempData["SuccessMessage"] = $"{product.Name} добавлен в корзину";
            }
            else
            {
                TempData["ErrorMessage"] = "Товар недоступен";
            }
            return RedirectToAction("Index", "Products");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            _cartService.RemoveFromCart(productId);
            TempData["SuccessMessage"] = "Товар удален из корзины";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            _cartService.ClearCart();
            TempData["SuccessMessage"] = "Корзина очищена";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            if (_cartService.GetCartItems().Count == 0)
            {
                TempData["ErrorMessage"] = "Ваша корзина пуста";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Корзина", Controller = "Cart", Action = "Index" },
                new() { Text = "Оформление заказа", IsActive = true }
            };

            ViewBag.CartItems = _cartService.GetCartItems();
            ViewBag.CartTotal = _cartService.GetCartTotal();
            ViewBag.CartItemsCount = _cartService.GetCartItemsCount();
            return View(new Order());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(Order order)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CartItems = _cartService.GetCartItems();
                ViewBag.CartTotal = _cartService.GetCartTotal();
                ViewBag.CartItemsCount = _cartService.GetCartItemsCount();
                return View(order);
            }

            var cartItems = _cartService.GetCartItems();
            if (cartItems.Count == 0)
            {
                TempData["ErrorMessage"] = "Ваша корзина пуста";
                return RedirectToAction(nameof(Index));
            }

            order.OrderDate = DateTime.Now;
            order.Total = _cartService.GetCartTotal();
            order.OrderItems = cartItems.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList();

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cartItems)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity -= item.Quantity;
                    _context.Products.Update(product);
                }
            }
            _context.SaveChanges();

            _cartService.ClearCart();
            TempData["SuccessMessage"] = "Заказ успешно оформлен!";
            return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
        }

        public IActionResult OrderConfirmation(int orderId)
        {
            var order = _context.Orders.Find(orderId);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.Breadcrumbs = new List<Breadcrumb>
            {
                new() { Text = "Главная", Controller = "Home", Action = "Index" },
                new() { Text = "Корзина", Controller = "Cart", Action = "Index" },
                new() { Text = "Заказ оформлен", IsActive = true }
            };

            return View(order);
        }
    }
}