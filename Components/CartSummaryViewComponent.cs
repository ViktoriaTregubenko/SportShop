using Microsoft.AspNetCore.Mvc;
using SportShop.Services;

namespace SportShop.Components
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly ICartService _cartService;

        public CartSummaryViewComponent(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IViewComponentResult Invoke()
        {
            return View(_cartService.GetCartItemsCount());
        }
    }
}