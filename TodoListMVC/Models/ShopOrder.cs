using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("ShopOrder")]
    public partial class ShopOrder
    {
        public ShopOrder()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        [Key]
        [Display(Name = "Mã đơn hàng")]
        public int OrderId { get; set; }

        [Display(Name = "Tài khoản")]
        public int AccountId { get; set; }

        [Display(Name = "Ngày đặt")]
        public DateTime OrderDate { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Người nhận")]
        public string ReceiverName { get; set; }

        [Required]
        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string Note { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Thanh toán")]
        public string PaymentMethod { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        // Số tiền được giảm (tài khoản Pro giảm 10%), TotalAmount là số tiền sau khi giảm
        [Display(Name = "Giảm giá")]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; }

        // Một đơn hàng có nhiều dòng sản phẩm
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        // Tổng tiền hàng trước khi giảm
        [NotMapped]
        public decimal SubTotal
        {
            get { return TotalAmount + DiscountAmount; }
        }
    }
}
