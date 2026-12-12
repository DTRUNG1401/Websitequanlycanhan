using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("ServicePlan")]
    public partial class ServicePlan
    {
        public ServicePlan()
        {
            Subscriptions = new HashSet<Subscription>();
        }

        [Key]
        [Display(Name = "Mã gói")]
        public int PlanId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tên gói")]
        public string PlanName { get; set; }

        [Display(Name = "Số tháng")]
        public int Months { get; set; }

        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Đang mở bán")]
        public bool IsActive { get; set; }

        public virtual ICollection<Subscription> Subscriptions { get; set; }
    }
}
