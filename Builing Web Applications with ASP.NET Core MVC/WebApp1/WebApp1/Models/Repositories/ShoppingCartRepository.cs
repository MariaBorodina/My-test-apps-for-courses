using System;
using System.Linq;

namespace WebApp1.Models
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly AppDbContext _context;

        public ShoppingCartRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void AddToCart(Tale tale)
        {
            var cart = GetCart();

            cart.AddToCart(tale);
        }

        public void ClearCart()
        {
            throw new NotImplementedException();
        }

        public ShoppingCart GetCart()
        {
            var cart = _context.ShoppingCarts.FirstOrDefault();

            if (cart == null)
            {
                cart = new ShoppingCart();
                _context.ShoppingCarts.Add(cart);
            }

            return cart;
        }
    }
}
