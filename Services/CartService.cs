using SportShop.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace SportShop.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "Cart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private List<CartItem> GetCartItemsFromSession()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cartJson = session.GetString(CartSessionKey);
            return cartJson == null ? new List<CartItem>() : 
                   JsonSerializer.Deserialize<List<CartItem>>(cartJson);
        }

        private void SaveCartItemsToSession(List<CartItem> cartItems)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString(CartSessionKey, JsonSerializer.Serialize(cartItems));
        }

        public void AddToCart(Product product)
        {
            var cartItems = GetCartItemsFromSession();
            var existingItem = cartItems.FirstOrDefault(x => x.ProductId == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                });
            }

            SaveCartItemsToSession(cartItems);
        }

        public List<CartItem> GetCartItems() => GetCartItemsFromSession();

        public void RemoveFromCart(int productId)
        {
            var cartItems = GetCartItemsFromSession();
            var item = cartItems.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cartItems.Remove(item);
                SaveCartItemsToSession(cartItems);
            }
        }

        public void ClearCart()
        {
            SaveCartItemsToSession(new List<CartItem>());
        }

        public decimal GetCartTotal() => GetCartItemsFromSession().Sum(x => x.TotalPrice);
        
        public int GetCartItemsCount()
        {
            return GetCartItemsFromSession().Sum(item => item.Quantity);
        }
    }
}