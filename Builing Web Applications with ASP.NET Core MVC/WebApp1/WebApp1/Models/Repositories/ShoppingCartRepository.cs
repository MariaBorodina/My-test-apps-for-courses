using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace WebApp1.Models
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly AppDbContext _context;
        public IHttpContextAccessor _httpContextAccessor { get; set; }
        private ShoppingCart _cart;

        public ShoppingCartRepository(AppDbContext appDbContext, IHttpContextAccessor httpContextAccessor)
        {
            _context = appDbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public void AddToCart(Tale tale)
        {
            _cart ??= GetCurrentCart();

            _cart.AddToCart(tale);

            _context.SaveChanges();
        }

        public void ClearCart()
        {
            _cart ??= GetCurrentCart();
            _cart.Items.Clear();
            _context.SaveChanges();
        }

        public ShoppingCart GetCart(string cartId)
        {
            if (_cart?.CartSessionId == cartId)
                return _cart;

            _cart = _context.ShoppingCarts
                .Include(shc => shc.Items)
                    .ThenInclude(item => item.Tale)
                .FirstOrDefault(cart => cart.CartSessionId == cartId);

            if (_cart == null)
            {
                _cart = new ShoppingCart() { CartSessionId = cartId };
                _context.ShoppingCarts.Add(_cart);
                _context.SaveChanges();
            }

            return _cart;
        }

        public ShoppingCart GetCurrentCart()
        {
            ISession session = _httpContextAccessor.HttpContext.Session;

            string cartId = session.GetString("CartId") ?? Guid.NewGuid().ToString();
            session.SetString("CartId", cartId);

            return GetCart(cartId);
        }
    }
}
