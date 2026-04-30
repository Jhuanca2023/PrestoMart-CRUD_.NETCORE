using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestomartCrud.Models
{
    [Table("products")]
    public class Product
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        
        [ForeignKey("Category")]
        public long CategoryId { get; set; }

        
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public double Price { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        public int MinStock { get; set; }

        [Required]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Supplier { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ExpirationDate { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required]
        public long RegistrationDate { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

      
        public virtual Category? Category { get; set; }
    }
}
