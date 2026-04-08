using SimpleStore.Data;
using SimpleStore.Models;

namespace SimpleStore.Repository
{
    public class ProductRepository : IRepository
    {
        ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext context)
        {
            _db = context;
        }
        public void Add(ProductEntity product)
        {
            _db.Products.Add(product);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var ProductToDelete = GetById(id);
            if (ProductToDelete != null)
            {
                ProductToDelete.IsDeleted = true;  
                _db.SaveChanges();
            }
        }

        public List<ProductEntity> GetAll()
        {
            return _db.Products.Where(p => !p.IsDeleted).ToList();
        }

        public ProductEntity GetById(int id)
        {
            return _db.Products.FirstOrDefault(p => p.Id == id);
        }

        public void Update(ProductEntity product)
        {
            _db.Products.Update(product);
            _db.SaveChanges();
        }
    }
}
