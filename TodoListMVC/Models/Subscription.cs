using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("Subscription")]
    public partial class Subscription
    {
        [Key]
        [Display(Name = "Mã đăng ký")]
        public int SubscriptionId { get; set; }

        [Display(Name = "Tài khoản")]
        public int AccountId { get; set; }

        [Display(Name = "Gói")]
        public int PlanId { get; set; }

        [Display(Name = "Ngày đăng ký")]
        public DateTime RegisterDate { get; set; }

        // Số tháng và giá được chép từ gói lúc đăng ký,
        // sau này gói đổi giá thì đăng ký cũ vẫn giữ đúng số tiền
        [Display(Name = "Số tháng")]
        public int Months { get; set; }

        [Display(Name = "Số tiền")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Display(Name = "Ngày bắt đầu")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Ngày hết hạn")]
        public DateTime? EndDate { get; set; }

        [ForeignKey("AccountId")]
        public virtual Account Account { get; set; }

        [ForeignKey("PlanId")]
        public virtual ServicePlan ServicePlan { get; set; }

        // Tình trạng để hiển thị: Chờ xác nhận, Đã hủy, Chờ đến lượt, Đang dùng, Hết hạn
        public string StateAt(DateTime now)
        {
            if (Status != SubscriptionStatus.Confirmed || !StartDate.HasValue || !EndDate.HasValue)
            {
                return Status;
            }
            if (now < StartDate.Value)
            {
                return SubscriptionStatus.Queued;
            }
            return now < EndDate.Value ? SubscriptionStatus.Active : SubscriptionStatus.Expired;
        }
    }
}
