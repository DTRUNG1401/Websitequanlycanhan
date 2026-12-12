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
        public IEnumerable<SelectListItem> OtherCategories { get; set; }

        public string Option { get; set; }
        public int? MoveToCategoryId { get; set; }

        // Phải còn ít nhất một danh sách
        public bool CanDelete
        {
            get { return CategoryCount > 1; }
        }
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
        public int TodayCount { get; set; }
        public int OverdueCount { get; set; }
        public int CartCount { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsPro { get; set; }

        // Số yêu cầu hỗ trợ đã được trả lời mà người dùng chưa đóng
        public int AnsweredTickets { get; set; }
    }
}
