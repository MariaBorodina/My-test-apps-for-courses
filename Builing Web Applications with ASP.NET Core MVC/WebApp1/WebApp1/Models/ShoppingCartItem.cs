namespace WebApp1.Models
{
    public class ShoppingCartItem
    {
        public int Id { get; set; }
        public int TaleId { get; set; }
        public Tale Tale { get; set; }
        public int Quantity { get; set; }
    }
}
