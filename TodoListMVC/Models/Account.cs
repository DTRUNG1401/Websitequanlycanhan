using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("Account")]
    public partial class Account
    {
        public Account()
        {
            Categories = new HashSet<Category>();
            Subscriptions = new HashSet<Subscription>();
            SupportTickets = new HashSet<SupportTicket>();
            CategoryShares = new HashSet<CategoryShare>();
        }

        [Key]
        [Display(Name = "Mã tài khoản")]
        public int AccountId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        [Required]
        [StringLength(64)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Required]
        [StringLength(32)]
        public string Salt { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Quản trị viên")]
        public bool IsAdmin { get; set; }

        [Display(Name = "Bị khóa")]
        public bool IsLocked { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        // Một tài khoản có nhiều danh sách công việc
        public virtual ICollection<Category> Categories { get; set; }

        // Các lần đăng ký gói Pro
        public virtual ICollection<Subscription> Subscriptions { get; set; }

        // Các yêu cầu hỗ trợ đã gửi
        public virtual ICollection<SupportTicket> SupportTickets { get; set; }

        // Các danh sách người khác chia sẻ cho tài khoản này
        public virtual ICollection<CategoryShare> CategoryShares { get; set; }
    }
}
