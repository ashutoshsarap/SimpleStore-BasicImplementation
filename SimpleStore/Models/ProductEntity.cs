using System.ComponentModel.DataAnnotations;

namespace SimpleStore.Models
{
    //Only visible to amdmin cuz it has some info that shouldnt be public like stock quantity, created at, updated at, and is deleted

    public class ProductEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [MaxLength(500, ErrorMessage ="Description cannot exceed 500 characters")]
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        //Using Soft delete
        public bool IsDeleted { get; set; }
        public bool InStock { get; set; }

    }
}
