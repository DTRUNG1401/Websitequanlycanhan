using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("SupportTicket")]
    public partial class SupportTicket
    {
        [Key]
        [Display(Name = "Mã yêu cầu")]
        public int TicketId { get; set; }

        [Display(Name = "Tài khoản")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [StringLength(2000, ErrorMessage = "Nội dung tối đa 2000 ký tự")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        [Display(Name = "Ưu tiên")]
        public bool IsPriority { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Display(Name = "Ngày gửi")]
        public DateTime CreatedDate { get; set; }

        [StringLength(2000)]
        [Display(Name = "Trả lời")]
        public string Reply { get; set; }

        [Display(Name = "Ngày trả lời")]
        public DateTime? ReplyDate { get; set; }

        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; }
    }
}
