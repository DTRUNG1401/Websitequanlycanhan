using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("OrderDetail")]
    public partial class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Display(Name = "Đơn hàng")]
        public int OrderId { get; set; }

        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        // Giá tại thời điểm đặt hàng (giá sản phẩm có thể đổi sau này)
        [Display(Name = "Đơn giá")]
        public decimal UnitPrice { get; set; }

        [ForeignKey("OrderId")]
        public virtual ShopOrder ShopOrder { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [NotMapped]
        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
