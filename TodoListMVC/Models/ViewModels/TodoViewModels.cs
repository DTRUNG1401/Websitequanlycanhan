using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    public class TodoListViewModel
    {
        // Danh sách đang xem; null = tất cả danh sách
        public Category CurrentCategory { get; set; }

        public string View { get; set; }
        public string Keyword { get; set; }
        public string Priority { get; set; }
        public string Sort { get; set; }

        // Lọc theo một ngày cụ thể (mở từ trang Lịch)
        public DateTime? Date { get; set; }

        public PagedList<TodoItem> Todos { get; set; }

        public Dictionary<string, int> ViewCounts { get; set; }

        // Các danh sách của người dùng (ô chọn khi thêm nhanh)
        public List<Category> Categories { get; set; }

        // Danh sách do người khác chia sẻ: tên chủ danh sách; danh sách của mình: null
        public string OwnerName { get; set; }

        // Số người đang dùng chung danh sách này
        public int MemberCount { get; set; }

        public bool IsShared
        {
            get { return OwnerName != null; }
        }

        public QuickAddModel QuickAdd { get; set; }

        public int? CurrentCategoryId
        {
            get { return CurrentCategory != null ? (int?)CurrentCategory.CategoryId : null; }
        }

        public string PageTitle
        {
            get
            {
                if (Date.HasValue)
                {
                    return "Công việc ngày " + DisplayHelper.FormatDate(Date.Value);
                }
                return CurrentCategory != null ? CurrentCategory.CategoryName : "Tất cả công việc";
            }
        }

        public bool HasFilter
        {
            get { return !string.IsNullOrEmpty(Keyword) || !string.IsNullOrEmpty(Priority) || Date.HasValue; }
        }

        public int CountOf(string view)
        {
            int count;
            return ViewCounts != null && ViewCounts.TryGetValue(view, out count) ? count : 0;
        }
    }

    public class QuickAddModel
    {
        [Required(ErrorMessage = "Nhập tên công việc")]
        [StringLength(200, ErrorMessage = "Tên công việc tối đa 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Chọn danh sách")]
        [Display(Name = "Danh sách")]
        public int? CategoryId { get; set; }

        [Display(Name = "Hạn")]
        public DateTime? DueDate { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class TodoFormViewModel
    {
        public int TodoId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên công việc")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên công việc từ 2 đến 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh sách")]
        [Display(Name = "Danh sách")]
        public int? CategoryId { get; set; }

        [StringLength(4000, ErrorMessage = "Ghi chú tối đa 4000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Ghi chú")]
        public string Description { get; set; }

        [Display(Name = "Ngày hạn")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Giờ")]
        public TimeSpan? DueTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn mức ưu tiên")]
        [Display(Name = "Mức ưu tiên")]
        public string Priority { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Display(Name = "Lặp lại")]
        public string RepeatType { get; set; }

        public bool IsEdit
        {
            get { return TodoId > 0; }
        }

        public DateTime? CombinedDueDate
        {
            get
            {
                if (!DueDate.HasValue)
                {
                    return null;
                }
                TimeSpan time = DueTime ?? new TimeSpan(23, 59, 0);
                return DueDate.Value.Date.Add(time);
            }
        }

        public static TodoFormViewModel FromEntity(TodoItem todo)
        {
            var model = new TodoFormViewModel
            {
                TodoId = todo.TodoId,
                Title = todo.Title,
                CategoryId = todo.CategoryId,
                Description = todo.Description,
                Priority = todo.Priority,
                Status = todo.Status,
                RepeatType = todo.RepeatType
            };
            if (todo.DueDate.HasValue)
            {
                model.DueDate = todo.DueDate.Value.Date;
                if (!DisplayHelper.IsAllDay(todo.DueDate.Value))
                {
                    model.DueTime = todo.DueDate.Value.TimeOfDay;
                }
            }
            return model;
        }

        public void ApplyTo(TodoItem todo)
        {
            todo.Title = Title.Trim();
            todo.CategoryId = CategoryId.GetValueOrDefault();
            todo.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
            todo.DueDate = CombinedDueDate;
            todo.Priority = Priority;
            todo.RepeatType = string.IsNullOrEmpty(RepeatType) ? null : RepeatType;
            TodoStatusChanger.SetStatus(todo, Status);
        }
    }

    public class TodoDetailsViewModel
    {
        public TodoItem Todo { get; set; }
        public List<SubTask> SubTasks { get; set; }
        public SubTaskFormModel NewSubTask { get; set; }

        public int SubTasksDone { get; set; }

        // Giới hạn việc con của tài khoản miễn phí, null = không giới hạn (Pro)
        public int? SubTaskLimit { get; set; }

        public bool ReachedSubTaskLimit
        {
            get { return SubTaskLimit.HasValue && SubTasks != null && SubTasks.Count >= SubTaskLimit.Value; }
        }

        public int Percent
        {
            get { return DisplayHelper.Percent(SubTasksDone, SubTasks != null ? SubTasks.Count : 0); }
        }
    }

    public class SubTaskFormModel
    {
        public int TodoId { get; set; }

        [Required(ErrorMessage = "Nhập tên việc con")]
        [StringLength(200, ErrorMessage = "Tên việc con tối đa 200 ký tự")]
        [Display(Name = "Việc con mới")]
        public string Title { get; set; }
    }

    public static class TodoStatusChanger
    {
        public static void SetStatus(TodoItem todo, string status)
        {
            if (status == TodoStatus.Done)
            {
                if (todo.Status != TodoStatus.Done || !todo.CompletedDate.HasValue)
                {
                    todo.CompletedDate = DateTime.Now;
                }
            }
            else
            {
                todo.CompletedDate = null;
            }
            todo.Status = status;
        }
    }

    public class CalendarViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<CalendarDay> Days { get; set; }
        public int TotalInMonth { get; set; }

        public DateTime FirstOfMonth
        {
            get { return new DateTime(Year, Month, 1); }
        }

        public DateTime PreviousMonth
        {
            get { return FirstOfMonth.AddMonths(-1); }
        }

        public DateTime NextMonth
        {
            get { return FirstOfMonth.AddMonths(1); }
        }

        public string Title
        {
            get { return "Tháng " + Month + "/" + Year; }
        }
    }

    // Lịch theo tuần (gói Pro)
    public class WeekViewModel
    {
        public DateTime WeekStart { get; set; }
        public List<CalendarDay> Days { get; set; }
        public bool Locked { get; set; }
        public int Total { get; set; }
        public int Done { get; set; }

        public DateTime WeekEnd
        {
            get { return WeekStart.AddDays(6); }
        }

        public string Title
        {
            get
            {
                return WeekStart.ToString("dd/MM") + " – " + WeekEnd.ToString("dd/MM/yyyy");
            }
        }
    }

    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public bool InMonth { get; set; }
        public bool IsToday { get; set; }
        public List<TodoItem> Todos { get; set; }
    }
}
