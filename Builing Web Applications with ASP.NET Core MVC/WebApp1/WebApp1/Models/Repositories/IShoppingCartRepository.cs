namespace WebApp1.Models
{
    public interface IShoppingCartRepository
    {
        ShoppingCart GetCart();
        void AddToCart(Tale tale);
        void ClearCart();
    }
}
