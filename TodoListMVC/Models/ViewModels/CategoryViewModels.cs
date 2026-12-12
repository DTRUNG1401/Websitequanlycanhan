using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    public class CategorySummary
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Color { get; set; }
        public int Total { get; set; }
        public int Done { get; set; }
        public int Overdue { get; set; }

        // Số người đang được chia sẻ (danh sách của mình)
        public int MemberCount { get; set; }

        // Tên chủ danh sách; khác null khi danh sách do người khác chia sẻ cho mình
        public string OwnerName { get; set; }

        public bool IsShared
        {
            get { return OwnerName != null; }
        }

        public int Open
        {
            get { return Total - Done; }
        }

        public int Percent
        {
            get { return DisplayHelper.Percent(Done, Total); }
        }
    }

    public class CategoryFormViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh sách")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên danh sách từ 2 đến 100 ký tự")]
        [Display(Name = "Tên danh sách")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn màu")]
        [Display(Name = "Màu")]
        public string Color { get; set; }

        public bool IsEdit
        {
            get { return CategoryId > 0; }
        }
    }

    public class CategoryDeleteViewModel
    {
        public Category Category { get; set; }
        public int TodoCount { get; set; }
        public int CategoryCount { get; set; }
        public int MemberCount { get; set; }
        public IEnumerable<SelectListItem> OtherCategories { get; set; }

        public string Option { get; set; }
        public int? MoveToCategoryId { get; set; }

        // Phải còn ít nhất một danh sách
        public bool CanDelete
        {
            get { return CategoryCount > 1; }
        }
    }

    // Trang chia sẻ danh sách của chủ danh sách
    public class ShareViewModel
    {
        public Category Category { get; set; }
        public List<ShareMember> Members { get; set; }

        // Chủ danh sách đang dùng Pro thì mới mời thêm người được
        public bool CanShare { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập hoặc email")]
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự")]
        [Display(Name = "Tên đăng nhập hoặc email")]
        public string Invite { get; set; }

        public bool IsFull
        {
            get { return Members != null && Members.Count >= ShareHelper.MaxMembers; }
        }
    }

    public class ShareMember
    {
        public int CategoryShareId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public DateTime SharedDate { get; set; }
    }

    public class DashboardViewModel
    {
        public string FullName { get; set; }
        public int Total { get; set; }
        public int Done { get; set; }
        public int InProgress { get; set; }
        public int NotStarted { get; set; }
        public int OverdueCount { get; set; }
        public int DueTodayCount { get; set; }
        public int DoneThisWeek { get; set; }

        public List<TodoItem> Overdue { get; set; }
        public List<TodoItem> Today { get; set; }
        public List<TodoItem> Upcoming { get; set; }
        public List<TodoItem> RecentlyDone { get; set; }
        public List<CategorySummary> Categories { get; set; }

        public int Percent
        {
            get { return DisplayHelper.Percent(Done, Total); }
        }
    }

    public class SidebarViewModel
    {
        public string Active { get; set; }
        public List<CategorySummary> Categories { get; set; }

        // Danh sách người khác chia sẻ cho mình
        public List<CategorySummary> SharedCategories { get; set; }
        public int TodayCount { get; set; }
        public int OverdueCount { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsPro { get; set; }

        // Số yêu cầu hỗ trợ đã được trả lời mà người dùng chưa đóng
        public int AnsweredTickets { get; set; }
    }
}
