using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("ProductType")]
    public partial class ProductType
    {
        public ProductType()
        {
            Products = new HashSet<Product>();
        }

        [Key]
        [Display(Name = "Mã loại")]
        public int ProductTypeId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Loại sản phẩm")]
        public string TypeName { get; set; }

        // Một loại có nhiều sản phẩm
        public virtual ICollection<Product> Products { get; set; }
    }
}
