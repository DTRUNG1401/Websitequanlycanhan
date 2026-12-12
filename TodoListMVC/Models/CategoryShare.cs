using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    // Một lượt chia sẻ: danh sách CategoryId được dùng chung với tài khoản AccountId
    [Table("CategoryShare")]
    public partial class CategoryShare
    {
        [Key]
        [Display(Name = "Mã chia sẻ")]
        public int CategoryShareId { get; set; }

        [Display(Name = "Danh sách")]
        public int CategoryId { get; set; }

        [Display(Name = "Người được chia sẻ")]
        public int AccountId { get; set; }

        [Display(Name = "Ngày chia sẻ")]
        public DateTime SharedDate { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; }
    }
}
