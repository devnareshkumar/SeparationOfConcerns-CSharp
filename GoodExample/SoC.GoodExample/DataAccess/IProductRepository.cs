namespace SoC.GoodExample.DataAccess
{
    public interface IProductRepository
    {
        bool HasSufficientStock(int productId, int quantity);
        void UpdateStock(int productId, int quantityChange);
    }
}
