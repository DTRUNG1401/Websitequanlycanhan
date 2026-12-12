using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    // ===== Quản lý đăng ký gói =====
    public class AdminSubscriptionListViewModel
    {
        public DateTime Now { get; set; }
        public string Filter { get; set; }
        public string Keyword { get; set; }
        public Dictionary<string, int> Counts { get; set; }
        public PagedList<Subscription> Subscriptions { get; set; }

        public int CountOf(string filter)
        {
            int n;
            return Counts.TryGetValue(filter ?? string.Empty, out n) ? n : 0;
        }
    }

    // ===== Sửa gói dịch vụ =====
    public class PlanFormViewModel
    {
        public int PlanId { get; set; }

        // Tên gói và số tháng chỉ để hiển thị, không cho sửa
        public string PlanName { get; set; }
        public int Months { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá gói.")]
        [Range(0, 10000000, ErrorMessage = "Giá gói từ 0 đến 10.000.000 đồng.")]
        [Display(Name = "Giá (đồng)")]
        public decimal? Price { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Đang mở bán")]
        public bool IsActive { get; set; }
    }

    public class AdminPlanRow
    {
        public ServicePlan Plan { get; set; }
        public int ActiveCount { get; set; }
        public int TotalCount { get; set; }
    }

    // ===== Quản lý yêu cầu hỗ trợ =====
    public class AdminTicketListViewModel
    {
        public string Status { get; set; }
        public string Keyword { get; set; }
        public Dictionary<string, int> Counts { get; set; }
        public PagedList<SupportTicket> Tickets { get; set; }

        public int CountOf(string status)
        {
            int n;
            return Counts.TryGetValue(status ?? string.Empty, out n) ? n : 0;
        }
    }

    public class AdminTicketViewModel
    {
        public SupportTicket Ticket { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung trả lời.")]
        [StringLength(2000, ErrorMessage = "Nội dung trả lời tối đa 2000 ký tự.")]
        [Display(Name = "Nội dung trả lời")]
        public string Reply { get; set; }
    }
}
