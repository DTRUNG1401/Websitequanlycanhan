using System;
using System.Linq;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    // Việc lặp lại (gói Pro): hoàn thành một lần thì tạo sẵn lần kế tiếp
    public static class RepeatHelper
    {
        // Gọi ngay sau khi công việc chuyển sang Hoàn thành. Trả về công việc mới (chưa SaveChanges) hoặc null.
        public static TodoItem CreateNext(TodoListDBContext db, TodoItem todo, DateTime now)
        {
            if (string.IsNullOrEmpty(todo.RepeatType) || !todo.DueDate.HasValue)
            {
                return null;
            }

            // Quyền lợi Pro tính theo chủ danh sách
            int categoryId = todo.CategoryId;
            int ownerId = db.Categories.Where(c => c.CategoryId == categoryId).Select(c => c.AccountId).FirstOrDefault();
            if (!ProHelper.IsPro(db, ownerId))
            {
                return null;
            }

            var next = new TodoItem
            {
                CategoryId = todo.CategoryId,
                Title = todo.Title,
                Description = todo.Description,
                DueDate = TodoRepeat.NextDue(todo.DueDate.Value, todo.RepeatType, now),
                Priority = todo.Priority,
                Status = TodoStatus.NotStarted,
                CreatedDate = now,
                RepeatType = todo.RepeatType
            };

            // Chép các việc con (chưa xong) sang lần mới
            int todoId = todo.TodoId;
            foreach (string title in db.SubTasks.Where(s => s.TodoId == todoId).OrderBy(s => s.SubTaskId).Select(s => s.Title).ToList())
            {
                next.SubTasks.Add(new SubTask { Title = title, IsDone = false });
            }

            // Lịch lặp chuyển sang công việc mới, mở lại việc cũ cũng không tạo trùng
            todo.RepeatType = null;
            db.TodoItems.Add(next);
            return next;
        }
    }
}
