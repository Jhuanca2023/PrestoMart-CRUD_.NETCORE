using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace PrestomartCrud.Models
{
  
    [Table("categories")]
    public class Category
    {
        [Key]
        public long Id { get; set; }


        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        
        [StringLength(100)]
        public string Icon { get; set; } = string.Empty;

        
        public virtual ICollection<Product>? Products { get; set; }
    }
}
