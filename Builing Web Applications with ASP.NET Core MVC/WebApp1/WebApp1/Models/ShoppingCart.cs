using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp1.Models
{
    public class ShoppingCart
    {
        public int Id { get; set; }

        [NotMapped]
        public decimal Total
        {
            get => 5;
        }

        [NotMapped]
        public int Count
        {
            get => Items.Count;
        }

        public List<ShoppingCartItem> Items { get; set; } = new List<ShoppingCartItem>();

        public static ShoppingCart GetCart(IServiceProvider services)
        {
            var repo = (IShoppingCartRepository)services.GetService(typeof(IShoppingCartRepository));
            return repo.GetCart();
        }


        public void AddToCart(Tale tale)
        {
            var item = Items.FirstOrDefault(i => i.TaleId == tale.Id);

            if (item == null)
                Items.Add(new ShoppingCartItem { Tale = tale, TaleId = tale.Id, Quantity = 1 });
            else
                item.Quantity++;
        }
    }
}
