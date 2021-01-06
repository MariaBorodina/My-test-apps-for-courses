using Microsoft.EntityFrameworkCore;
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

            _context.SaveChanges();
        }

        public void ClearCart()
        {
            throw new NotImplementedException();
        }

        public ShoppingCart GetCart()
        {
            var cart = _context.ShoppingCarts.Include(shc => shc.Items).ThenInclude(item => item.Tale).FirstOrDefault();

            if (cart == null)
            {
                cart = new ShoppingCart();
                _context.ShoppingCarts.Add(cart);
                _context.SaveChanges();
            }

            return cart;
        }
    }
}
