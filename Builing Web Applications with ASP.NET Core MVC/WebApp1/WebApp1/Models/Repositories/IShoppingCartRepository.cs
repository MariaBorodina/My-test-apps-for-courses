using System;

namespace WebApp1.Models
{
    public interface IShoppingCartRepository
    {
        ShoppingCart GetCurrentCart();
        ShoppingCart GetCart(string cartId);
        void AddToCart(Tale tale);
        void ClearCart();
    }
}
