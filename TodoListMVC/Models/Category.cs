using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("Category")]
    public partial class Category
    {
        public Category()
        {
            TodoItems = new HashSet<TodoItem>();
            Shares = new HashSet<CategoryShare>();
        }

        [Key]
        [Display(Name = "Mã danh sách")]
        public int CategoryId { get; set; }

        [Display(Name = "Tài khoản")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh sách")]
        [StringLength(100, ErrorMessage = "Tên danh sách tối đa 100 ký tự")]
        [Display(Name = "Tên danh sách")]
        public string CategoryName { get; set; }

        // Màu nhận diện dạng #RRGGBB
        [Required]
        [StringLength(7)]
        [Display(Name = "Màu")]
        public string Color { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        // Danh sách thuộc về một tài khoản (khóa ngoại AccountId)
        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; }

        // Một danh sách có nhiều công việc
        public virtual ICollection<TodoItem> TodoItems { get; set; }

        // Những người được chủ danh sách mời dùng chung
        public virtual ICollection<CategoryShare> Shares { get; set; }
    }
}
