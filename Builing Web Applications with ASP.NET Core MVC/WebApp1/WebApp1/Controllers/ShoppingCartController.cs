using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp1.Models;

namespace WebApp1.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly ITaleRepository _taleRepository;
        private readonly IShoppingCartRepository _shoppingCartRepository;

        public ShoppingCartController(ITaleRepository taleRepository, IShoppingCartRepository shoppingCartRepository)
        {
            _taleRepository = taleRepository;
            _shoppingCartRepository = shoppingCartRepository;
        }

        public IActionResult AddToShoppingCart(int taleID)
        {
            var tale = _taleRepository.GetTale(taleID);
            if (tale == null)
                return NotFound();

            _shoppingCartRepository.AddToCart(tale);

            return RedirectToAction(actionName: "ShowCart");
        }

        public ViewResult ShowCart()
        {
            return View(_shoppingCartRepository.GetCurrentCart());
        }
    }
}
