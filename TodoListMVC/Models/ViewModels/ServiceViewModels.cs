using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    // ===== Gói Pro =====
    public class PlanCardViewModel
    {
        public ServicePlan Plan { get; set; }
        public decimal MonthlyPrice { get; set; }
        public int SavingPercent { get; set; }
        public bool IsBest { get; set; }
    }

    public class ServiceIndexViewModel
    {
        public List<PlanCardViewModel> Plans { get; set; }
        public DateTime? ProUntil { get; set; }
        public DateTime? TrialUntil { get; set; }
        public Subscription Pending { get; set; }
        public int CategoryCount { get; set; }

        public bool IsPro
        {
            get { return ProUntil.HasValue; }
        }

        // Đang là Pro nhờ 14 ngày dùng thử, chưa có gói trả phí nối tiếp
        public bool IsTrial
        {
            get { return TrialUntil.HasValue && ProUntil.HasValue && ProUntil.Value <= TrialUntil.Value; }
        }
    }

    public class ServiceRegisterViewModel
    {
        public ServicePlan Plan { get; set; }
        public DateTime? ProUntil { get; set; }
        public string TransferNote { get; set; }
    }

    public class MySubscriptionViewModel
    {
        public DateTime Now { get; set; }
        public DateTime? ProUntil { get; set; }
        public DateTime? TrialUntil { get; set; }
        public int CategoryCount { get; set; }
        public string TransferNote { get; set; }
        public List<Subscription> Subscriptions { get; set; }

        public bool IsPro
        {
            get { return ProUntil.HasValue; }
        }

        public bool IsTrial
        {
            get { return TrialUntil.HasValue && ProUntil.HasValue && ProUntil.Value <= TrialUntil.Value; }
        }

        public int DaysLeft
        {
            get { return ProUntil.HasValue ? (int)Math.Ceiling((ProUntil.Value - Now).TotalDays) : 0; }
        }
    }

    // Dữ liệu cho khung thông tin chuyển khoản
    public class BankInfoModel
    {
        public decimal Amount { get; set; }
        public string TransferNote { get; set; }
    }

    // ===== Hỗ trợ =====
    public class TicketListViewModel
    {
        // null = tất cả trạng thái
        public string Status { get; set; }
        public Dictionary<string, int> Counts { get; set; }
        public PagedList<SupportTicket> Tickets { get; set; }
        public bool IsPro { get; set; }

        public int CountOf(string status)
        {
            int n;
            return Counts.TryGetValue(status ?? string.Empty, out n) ? n : 0;
        }
    }

    public class TicketFormViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
        [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
        [Display(Name = "Tiêu đề")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
        [StringLength(2000, ErrorMessage = "Nội dung tối đa 2000 ký tự.")]
        [Display(Name = "Nội dung cần hỗ trợ")]
        public string Content { get; set; }

        public bool IsPro { get; set; }
    }
}
