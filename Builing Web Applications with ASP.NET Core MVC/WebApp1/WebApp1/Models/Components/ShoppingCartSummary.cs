using Microsoft.AspNetCore.Mvc;
using WebApp1.ViewModels;

namespace WebApp1.Models.Components
{
    public class ShoppingCartSummary : ViewComponent
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;

        public ShoppingCartSummary(IShoppingCartRepository shoppingCartRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
        }

        public IViewComponentResult Invoke()
        {
            var cart = _shoppingCartRepository.GetCurrentCart();
            return View(new ShoppingCartViewModel() { Count = cart.Count, Total = cart.Total });
        }
    }
}
