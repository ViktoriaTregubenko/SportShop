using SportShop.Models;
using System.Collections.Generic;

namespace SportShop.Services
{
    public interface ICartService
    {
        void AddToCart(Product product);
        void RemoveFromCart(int productId);
        void ClearCart();
        List<CartItem> GetCartItems();
        decimal GetCartTotal();
        int GetCartItemsCount(); 
    }
}