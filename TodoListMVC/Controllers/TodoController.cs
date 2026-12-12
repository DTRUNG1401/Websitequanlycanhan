using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    public class TodoController : AppController
    {
        private const int PageSize = 10; // 10 công việc / trang

        public ActionResult Index(int? id, string view, string keyword, string priority, string sort, DateTime? date, int page = 1)
        {
            Category category = null;
            string ownerName = null;
            int memberCount = 0;
            // Trang "Tất cả", "Hôm nay"... chỉ gồm danh sách của mình; danh sách được chia sẻ xem riêng từng cái
            IQueryable<TodoItem> todos = MyTodos;

            if (id.HasValue)
            {
                int categoryId = id.Value;
                category = AccessibleCategories.Include(c => c.Account).FirstOrDefault(c => c.CategoryId == categoryId);
                if (category == null)
                {
                    return HttpNotFound();
                }
                todos = AccessibleTodos.Where(t => t.CategoryId == categoryId);
                ownerName = category.AccountId == CurrentAccountId ? null : category.Account.FullName;
                memberCount = db.CategoryShares.Count(s => s.CategoryId == categoryId);
            }
            todos = todos.Include(t => t.Category).Include(t => t.SubTasks);

            // Bộ lọc dùng chung cho mọi tab: từ khóa, mức ưu tiên, ngày
            todos = todos.ApplyKeyword(keyword);
            if (!string.IsNullOrEmpty(priority) && TodoPriority.All.Contains(priority))
            {
                todos = todos.Where(t => t.Priority == priority);
            }
            else
            {
                priority = null;
            }
            if (date.HasValue)
            {
                DateTime from = date.Value.Date, to = from.AddDays(1);
                todos = todos.Where(t => t.DueDate >= from && t.DueDate < to);
            }

            DateTime now = DateTime.Now;
            view = TodoViews.Normalize(view);
            sort = TodoSorts.All.Any(s => s[0] == sort) ? sort : TodoSorts.DueDate;

            var counts = new Dictionary<string, int>();
            foreach (var tab in TodoViews.Tabs)
            {
                counts[tab[0]] = todos.ApplyView(tab[0], now).Count();
            }

            var model = new TodoListViewModel
            {
                CurrentCategory = category,
                View = view,
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Priority = priority,
                Sort = sort,
                Date = date.HasValue ? (DateTime?)date.Value.Date : null,
                Todos = new PagedList<TodoItem>(todos.ApplyView(view, now).ApplySort(sort), page, PageSize),
                ViewCounts = counts,
                Categories = MyCategories.OrderBy(c => c.CategoryId).ToList(),
                OwnerName = ownerName,
                MemberCount = memberCount,
                QuickAdd = new QuickAddModel { CategoryId = id, DueDate = date }
            };
            return View(model);
        }

        // GET: /Todo/Details/5 - Chi tiết công việc + việc con
        public ActionResult Details(int id)
        {
            TodoItem todo = AccessibleTodos.Include(t => t.Category).FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }
            return View(BuildDetails(todo, new SubTaskFormModel { TodoId = todo.TodoId }));
        }

        // GET: /Todo/Create?categoryId=1
        public ActionResult Create(int? categoryId, DateTime? date)
        {
            if (!MyCategories.Any())
            {
                SetError("Bạn cần tạo ít nhất một danh sách trước khi thêm công việc.");
                return RedirectToAction("Create", "Category");
            }

            PopulateDropdowns(categoryId);
            return View(new TodoFormViewModel
            {
                CategoryId = categoryId,
                DueDate = date,
                Priority = TodoPriority.Medium,
                Status = TodoStatus.NotStarted
            });
        }

        // POST: /Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TodoFormViewModel model)
        {
            model.TodoId = 0;
            KeepRepeatIfLocked(model, null);
            ValidateForm(model, null);
            if (!ModelState.IsValid)
            {
                PopulateDropdowns(model.CategoryId);
                return View(model);
            }

            var todo = new TodoItem { CreatedDate = DateTime.Now, Status = TodoStatus.NotStarted };
            model.ApplyTo(todo);
            db.TodoItems.Add(todo);
            TodoItem next = todo.IsDone ? RepeatHelper.CreateNext(db, todo, DateTime.Now) : null;
            db.SaveChanges();

            SetSuccess("Đã thêm công việc \"" + todo.Title + "\"." + RepeatNote(next));
            return RedirectToAction("Details", new { id = todo.TodoId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult QuickAdd([Bind(Prefix = "QuickAdd")] QuickAddModel model)
        {
            string returnUrl = model != null ? model.ReturnUrl : null;
            if (model == null || !ModelState.IsValid)
            {
                SetError(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
                    ?? "Dữ liệu không hợp lệ.");
                return RedirectToLocal(returnUrl, "Index");
            }

            int categoryId = model.CategoryId.Value;
            if (!AccessibleCategories.Any(c => c.CategoryId == categoryId))
            {
                return HttpNotFound();
            }

            var todo = new TodoItem
            {
                CategoryId = categoryId,
                Title = model.Title.Trim(),
                DueDate = model.DueDate.HasValue ? (DateTime?)model.DueDate.Value.Date.AddHours(23).AddMinutes(59) : null,
                Priority = TodoPriority.Medium,
                Status = TodoStatus.NotStarted,
                CreatedDate = DateTime.Now
            };
            db.TodoItems.Add(todo);
            db.SaveChanges();

            SetSuccess("Đã thêm \"" + todo.Title + "\".");
            return RedirectToLocal(returnUrl, "Index");
        }

        // GET: /Todo/Edit/5
        public ActionResult Edit(int id)
        {
            TodoItem todo = AccessibleTodos.FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }

            PopulateDropdowns(todo.CategoryId);
            return View(TodoFormViewModel.FromEntity(todo));
        }

        // POST: /Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TodoFormViewModel model)
        {
            int todoId = model.TodoId;
            TodoItem todo = AccessibleTodos.FirstOrDefault(t => t.TodoId == todoId);
            if (todo == null)
            {
                return HttpNotFound();
            }

            KeepRepeatIfLocked(model, todo.RepeatType);
            ValidateForm(model, todo.RepeatType);
            // Việc trong danh sách người khác chia sẻ thì giữ nguyên ở danh sách đó
            int currentCategoryId = todo.CategoryId;
            if (model.CategoryId.HasValue && model.CategoryId.Value != currentCategoryId && !MyCategories.Any(c => c.CategoryId == currentCategoryId))
            {
                ModelState.AddModelError("CategoryId", "Công việc trong danh sách được chia sẻ không chuyển sang danh sách khác được.");
            }
            if (!ModelState.IsValid)
            {
                PopulateDropdowns(todo.CategoryId);
                return View(model);
            }

            bool wasDone = todo.IsDone;
            model.ApplyTo(todo);
            TodoItem next = !wasDone && todo.IsDone ? RepeatHelper.CreateNext(db, todo, DateTime.Now) : null;
            db.SaveChanges();

            SetSuccess("Đã lưu thay đổi của công việc \"" + todo.Title + "\"." + RepeatNote(next));
            return RedirectToAction("Details", new { id = todo.TodoId });
        }

        // GET: /Todo/Delete/5 - Trang xác nhận xóa
        public ActionResult Delete(int id)
        {
            TodoItem todo = AccessibleTodos.Include(t => t.Category).Include(t => t.SubTasks).FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }
            return View(todo);
        }

        // POST: /Todo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TodoItem todo = AccessibleTodos.FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }

            int categoryId = todo.CategoryId;
            string title = todo.Title;

            db.TodoItems.Remove(todo);
            db.SaveChanges();

            SetSuccess("Đã xóa công việc \"" + title + "\".");
            return RedirectToAction("Index", new { id = categoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleComplete(int id, string returnUrl)
        {
            TodoItem todo = AccessibleTodos.FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }

            bool done = todo.Status != TodoStatus.Done;
            TodoStatusChanger.SetStatus(todo, done ? TodoStatus.Done : TodoStatus.NotStarted);
            TodoItem next = done ? RepeatHelper.CreateNext(db, todo, DateTime.Now) : null;
            db.SaveChanges();

            SetSuccess(done ? "Đã hoàn thành \"" + todo.Title + "\"." + RepeatNote(next) : "Đã mở lại \"" + todo.Title + "\".");
            return RedirectToLocal(returnUrl, "Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetStatus(int id, string status)
        {
            TodoItem todo = AccessibleTodos.FirstOrDefault(t => t.TodoId == id);
            if (todo == null)
            {
                return HttpNotFound();
            }
            if (!TodoStatus.All.Contains(status))
            {
                SetError("Trạng thái không hợp lệ.");
                return RedirectToAction("Details", new { id });
            }

            bool wasDone = todo.IsDone;
            TodoStatusChanger.SetStatus(todo, status);
            TodoItem next = !wasDone && todo.IsDone ? RepeatHelper.CreateNext(db, todo, DateTime.Now) : null;
            db.SaveChanges();

            SetSuccess("Đã chuyển \"" + todo.Title + "\" sang \"" + status + "\"." + RepeatNote(next));
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSubTask([Bind(Prefix = "NewSubTask")] SubTaskFormModel form)
        {
            if (form == null)
            {
                return HttpNotFound();
            }

            int todoId = form.TodoId;
            TodoItem todo = AccessibleTodos.Include(t => t.Category).FirstOrDefault(t => t.TodoId == todoId);
            if (todo == null)
            {
                return HttpNotFound();
            }

            // Tài khoản miễn phí: tối đa 5 việc con mỗi công việc
            if (ModelState.IsValid && db.SubTasks.Count(s => s.TodoId == todoId) >= ProBenefits.FreeSubTaskLimit && !ListOwnerIsPro(todo.CategoryId))
            {
                ModelState.AddModelError("NewSubTask.Title", "Tài khoản miễn phí thêm được tối đa " + ProBenefits.FreeSubTaskLimit + " việc con cho mỗi công việc. Nâng cấp Pro để thêm không giới hạn.");
            }
            if (!ModelState.IsValid)
            {
                return View("Details", BuildDetails(todo, form));
            }

            db.SubTasks.Add(new SubTask { TodoId = todo.TodoId, Title = form.Title.Trim(), IsDone = false });
            db.SaveChanges();

            // Post/Redirect/Get: tránh thêm trùng khi bấm F5
            return Redirect(Url.Action("Details", new { id = todo.TodoId }) + "#viec-con");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleSubTask(int id)
        {
            SubTask subTask = FindMySubTask(id);
            if (subTask == null)
            {
                return HttpNotFound();
            }

            subTask.IsDone = !subTask.IsDone;
            db.SaveChanges();
            return Redirect(Url.Action("Details", new { id = subTask.TodoId }) + "#viec-con");
        }

        // POST: /Todo/DeleteSubTask/7
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSubTask(int id)
        {
            SubTask subTask = FindMySubTask(id);
            if (subTask == null)
            {
                return HttpNotFound();
            }

            int todoId = subTask.TodoId;
            db.SubTasks.Remove(subTask);
            db.SaveChanges();
            return Redirect(Url.Action("Details", new { id = todoId }) + "#viec-con");
        }

        public ActionResult Calendar(int? year, int? month)
        {
            DateTime today = DateTime.Today;
            int y = year.GetValueOrDefault(today.Year);
            int m = month.GetValueOrDefault(today.Month);
            if (y < 2000 || y > 2100 || m < 1 || m > 12)
            {
                y = today.Year;
                m = today.Month;
            }

            var first = new DateTime(y, m, 1);
            int offset = ((int)first.DayOfWeek + 6) % 7;
            DateTime gridStart = first.AddDays(-offset);
            DateTime gridEnd = gridStart.AddDays(42);

            var todos = MyTodos
                .Include(t => t.Category)
                .Where(t => t.DueDate >= gridStart && t.DueDate < gridEnd)
                .OrderBy(t => t.DueDate)
                .ToList();

            var days = new List<CalendarDay>();
            for (int i = 0; i < 42; i++)
            {
                DateTime d = gridStart.AddDays(i);
                days.Add(new CalendarDay
                {
                    Date = d,
                    InMonth = d.Month == m,
                    IsToday = d == today,
                    Todos = todos.Where(t => t.DueDate.Value.Date == d).ToList()
                });
            }

            return View(new CalendarViewModel
            {
                Year = y,
                Month = m,
                Days = days,
                TotalInMonth = todos.Count(t => t.DueDate.Value.Month == m && t.DueDate.Value.Year == y)
            });
        }

        // GET: /Todo/Week?date=2026-12-14 - Lịch theo tuần (gói Pro), tuần bắt đầu từ thứ 2
        public ActionResult Week(DateTime? date)
        {
            DateTime today = DateTime.Today;
            DateTime day = date.HasValue && date.Value.Year >= 2000 && date.Value.Year <= 2100 ? date.Value.Date : today;
            DateTime start = day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
            var model = new WeekViewModel { WeekStart = start, Days = new List<CalendarDay>() };

            if (!CurrentIsPro)
            {
                model.Locked = true;
                return View(model);
            }

            DateTime end = start.AddDays(7);
            var todos = MyTodos
                .Include(t => t.Category)
                .Where(t => t.DueDate >= start && t.DueDate < end)
                .OrderBy(t => t.DueDate)
                .ToList();

            for (int i = 0; i < 7; i++)
            {
                DateTime d = start.AddDays(i);
                model.Days.Add(new CalendarDay
                {
                    Date = d,
                    InMonth = true,
                    IsToday = d == today,
                    Todos = todos.Where(t => t.DueDate.Value.Date == d).ToList()
                });
            }
            model.Total = todos.Count;
            model.Done = todos.Count(t => t.IsDone);
            return View(model);
        }

        public ActionResult Export(int? id, string view, string keyword, string priority, string sort, DateTime? date)
        {
            IQueryable<TodoItem> todos = MyTodos;
            if (id.HasValue)
            {
                int categoryId = id.Value;
                todos = AccessibleTodos.Where(t => t.CategoryId == categoryId);
            }
            todos = todos.Include(t => t.Category).Include(t => t.SubTasks);
            todos = todos.ApplyKeyword(keyword);
            if (!string.IsNullOrEmpty(priority) && TodoPriority.All.Contains(priority))
            {
                todos = todos.Where(t => t.Priority == priority);
            }
            if (date.HasValue)
            {
                DateTime from = date.Value.Date, to = from.AddDays(1);
                todos = todos.Where(t => t.DueDate >= from && t.DueDate < to);
            }

            var list = todos.ApplyView(TodoViews.Normalize(view), DateTime.Now)
                .ApplySort(TodoSorts.All.Any(s => s[0] == sort) ? sort : TodoSorts.DueDate)
                .ToList();

            var headers = new[] { "Mã", "Công việc", "Danh sách", "Hạn", "Ưu tiên", "Trạng thái", "Việc con", "Ngày tạo", "Ngày hoàn thành", "Ghi chú" };
            var widths = new double[] { 7, 44, 16, 20, 12, 13, 10, 18, 18, 50 };
            var rows = list.Select(t => new object[]
            {
                t.TodoId,
                t.Title,
                t.Category.CategoryName,
                t.DueDate.HasValue ? DisplayHelper.FormatDueLong(t.DueDate) : null,
                t.Priority,
                t.IsOverdue ? t.Status + " (quá hạn)" : t.Status,
                t.SubTasks.Count == 0 ? null : t.SubTasks.Count(s => s.IsDone) + "/" + t.SubTasks.Count,
                DisplayHelper.FormatDateTime(t.CreatedDate),
                t.CompletedDate.HasValue ? DisplayHelper.FormatDateTime(t.CompletedDate.Value) : null,
                t.Description
            });

            byte[] file = ExcelExporter.Build("Công việc", headers, widths, rows);
            return File(file, ExcelExporter.ContentType, "cong-viec-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".xlsx");
        }

        private TodoDetailsViewModel BuildDetails(TodoItem todo, SubTaskFormModel form)
        {
            int todoId = todo.TodoId;
            var subTasks = db.SubTasks.Where(s => s.TodoId == todoId).OrderBy(s => s.SubTaskId).ToList();
            return new TodoDetailsViewModel
            {
                Todo = todo,
                SubTasks = subTasks,
                SubTasksDone = subTasks.Count(s => s.IsDone),
                SubTaskLimit = ListOwnerIsPro(todo.CategoryId) ? (int?)null : ProBenefits.FreeSubTaskLimit,
                NewSubTask = form
            };
        }

        // Việc con thuộc công việc tôi được sửa (của mình hoặc trong danh sách được chia sẻ)
        private SubTask FindMySubTask(int id)
        {
            IQueryable<int> todoIds = AccessibleTodos.Select(t => t.TodoId);
            return db.SubTasks.FirstOrDefault(s => s.SubTaskId == id && todoIds.Contains(s.TodoId));
        }

        // Ô "Lặp lại" bị khóa (không phải Pro) thì trình duyệt không gửi lên: giữ nguyên giá trị cũ
        private void KeepRepeatIfLocked(TodoFormViewModel model, string existing)
        {
            if (Request.Form["RepeatType"] == null)
            {
                model.RepeatType = model.DueDate.HasValue ? existing : null;
            }
        }

        private string RepeatNote(TodoItem next)
        {
            return next == null ? string.Empty : " Đã tạo lần kế tiếp, hạn " + DisplayHelper.FormatDueLong(next.DueDate) + ".";
        }

        // Kiểm tra thêm ở server ngoài DataAnnotations
        private void ValidateForm(TodoFormViewModel model, string existingRepeat)
        {
            if (model.CategoryId.HasValue)
            {
                int categoryId = model.CategoryId.Value;
                if (!AccessibleCategories.Any(c => c.CategoryId == categoryId))
                {
                    ModelState.AddModelError("CategoryId", "Danh sách không tồn tại.");
                }
            }
            if (!string.IsNullOrEmpty(model.Priority) && !TodoPriority.All.Contains(model.Priority))
            {
                ModelState.AddModelError("Priority", "Mức ưu tiên không hợp lệ.");
            }
            if (!string.IsNullOrEmpty(model.Status) && !TodoStatus.All.Contains(model.Status))
            {
                ModelState.AddModelError("Status", "Trạng thái không hợp lệ.");
            }
            if (model.DueTime.HasValue && !model.DueDate.HasValue)
            {
                ModelState.AddModelError("DueDate", "Chọn ngày hạn trước khi chọn giờ.");
            }
            if (model.DueTime.HasValue && (model.DueTime.Value < TimeSpan.Zero || model.DueTime.Value >= TimeSpan.FromDays(1)))
            {
                ModelState.AddModelError("DueTime", "Giờ không hợp lệ.");
            }
            if (model.DueDate.HasValue && (model.DueDate.Value.Year < 2000 || model.DueDate.Value.Year > 2100))
            {
                ModelState.AddModelError("DueDate", "Ngày hạn phải trong khoảng năm 2000 – 2100.");
            }
            if (!string.IsNullOrEmpty(model.RepeatType))
            {
                if (!TodoRepeat.All.Contains(model.RepeatType))
                {
                    ModelState.AddModelError("RepeatType", "Kiểu lặp lại không hợp lệ.");
                }
                else if (!model.DueDate.HasValue)
                {
                    ModelState.AddModelError("RepeatType", "Chọn ngày hạn để công việc lặp lại.");
                }
                else if (model.RepeatType != existingRepeat && model.CategoryId.HasValue && !ListOwnerIsPro(model.CategoryId.Value))
                {
                    ModelState.AddModelError("RepeatType", "Lặp lại công việc là quyền lợi của gói Pro.");
                }
            }
        }

        private void PopulateDropdowns(int? categoryId = null)
        {
            // Ô chọn danh sách: danh sách của mình trước, danh sách được chia sẻ xếp vào nhóm riêng
            var mine = MyCategories.OrderBy(c => c.CategoryId)
                .Select(c => new { c.CategoryId, c.CategoryName, Group = "Danh sách của tôi" }).ToList();
            var shared = SharedWithMe.OrderBy(c => c.CategoryName)
                .Select(c => new { c.CategoryId, c.CategoryName, Group = "Được chia sẻ với tôi" }).ToList();
            ViewBag.Categories = shared.Count == 0
                ? new SelectList(mine, "CategoryId", "CategoryName")
                : new SelectList(mine.Concat(shared), "CategoryId", "CategoryName", "Group", null, null);
            ViewBag.Priorities = new SelectList(TodoPriority.All);
            ViewBag.Statuses = new SelectList(TodoStatus.All);
            ViewBag.Repeats = new SelectList(TodoRepeat.All);
            // Việc lặp lại tính theo chủ danh sách (danh sách được chia sẻ thì chủ luôn đang dùng Pro)
            bool canRepeat = CurrentIsPro;
            if (categoryId.HasValue)
            {
                int id = categoryId.Value;
                if (AccessibleCategories.Any(c => c.CategoryId == id))
                {
                    canRepeat = ListOwnerIsPro(id);
                }
            }
            ViewBag.CanRepeat = canRepeat;
        }
    }
}
