using System.ComponentModel.DataAnnotations;

namespace SimpleStore.Models
{
    public class ProductDTO
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public bool InStock { get; set; } 

    }
}
