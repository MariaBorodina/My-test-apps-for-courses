using Microsoft.AspNetCore.Mvc;
using WebApp1.ViewModels;

namespace WebApp1.Models.Components
{
    public class ShoppingCartSummary : ViewComponent
    {
        private readonly ShoppingCart _shoppingCart;

        public ShoppingCartSummary(ShoppingCart shoppingCart)
        {
            _shoppingCart = shoppingCart;
        }

        public IViewComponentResult Invoke()
        {
            return View(new ShoppingCartViewModel() { Count = _shoppingCart.Count, Total = _shoppingCart.Total });
        }
    }
}
