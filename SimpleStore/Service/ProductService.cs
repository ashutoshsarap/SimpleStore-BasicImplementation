using SimpleStore.Models;
using SimpleStore.Repository;

namespace SimpleStore.Service
{
    public class ProductService : IProductService
    {

        private readonly IRepository _repository;
        public ProductService(IRepository repository)
        {
            _repository = repository;
        }
        public void AddProduct(ProductDTO product)
        {
            if (ProductNameStartWithSpecialChar(product))
            {
                throw new ArgumentException("Product name cannot start with a special character.");
            }

            ProductEntity productEntity = new ProductEntity()
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false,
                InStock = product.StockQuantity > 0
            };
            
            _repository.Add(productEntity);
        }

        public void DeleteProduct(int id)
        {
            _repository.Delete(id);
        }

        public List<ProductDTO> GetAllProducts()
        {
            return _repository.GetAll().Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                InStock = p.StockQuantity > 0
            }).ToList();
        }

        public ProductDTO GetProductById(int id)
        {
            var FetchedProduct = _repository.GetById(id);

            if (FetchedProduct == null || FetchedProduct.IsDeleted==true)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            ProductDTO ResponseProductDto = new ProductDTO()
            {
                Id = FetchedProduct.Id,
                Name = FetchedProduct.Name,
                Description = FetchedProduct.Description,
                Price = FetchedProduct.Price,
                StockQuantity = FetchedProduct.StockQuantity,
                InStock = FetchedProduct.StockQuantity > 0
            };

            return ResponseProductDto;
        }

        public void UpdateProduct(ProductDTO product)
        {
            var fetchedProduct = _repository.GetById(product.Id);

            if (fetchedProduct == null || fetchedProduct.IsDeleted==true)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            if (ProductNameStartWithSpecialChar(product))
            {
                throw new ArgumentException("Product name cannot start with a special character.");
            }

            if (product.StockQuantity < 0)
            {
                throw new ArgumentException("Stock quantity cannot be negative.");
            }

            if (product.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative.");
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }

            if (product.StockQuantity == 0)
            {
                fetchedProduct.InStock = true;
            }

            fetchedProduct.Name = product.Name;
            fetchedProduct.Description = product.Description;
            fetchedProduct.Price = product.Price;
            fetchedProduct.StockQuantity = product.StockQuantity;
            fetchedProduct.UpdatedAt = DateTime.UtcNow;
            
            _repository.Update(fetchedProduct);
        }

        //Using custom methods for checking some conditions
        public bool ProductNameStartWithSpecialChar(ProductDTO product)
        {
            char[] specialChars = {'!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+',
                '[', ']', '{', '}', '\\', '|', ';', ':', '\'', '"', ',', '<', '.', '>', '/', '?'
            };
            if (product.Name.StartsWith(specialChars))
            {
                return true;
            }
            return false;
        }
    }
}
