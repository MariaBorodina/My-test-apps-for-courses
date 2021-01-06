using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WebApp1.Models
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        public string CartSessionId { get; set; }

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
