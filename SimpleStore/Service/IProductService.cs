using SimpleStore.Models;

namespace SimpleStore.Service
{
    public interface IProductService
    {

        public List<ProductDTO> GetAllProducts();
        public ProductDTO GetProductById(int id);
        public void AddProduct(ProductDTO product);
        public void UpdateProduct(ProductDTO product);
        public void DeleteProduct(int id);

    }
}
