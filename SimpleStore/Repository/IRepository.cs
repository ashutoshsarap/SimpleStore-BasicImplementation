using SimpleStore.Models;

namespace SimpleStore.Repository
{
    public interface IRepository
    {

        public List<ProductEntity> GetAll();
        public ProductEntity GetById(int id);
        public void Add(ProductEntity product);
        public void Update(ProductEntity product);
        public void Delete(int id);

    }
}
