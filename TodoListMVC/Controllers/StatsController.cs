using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Thống kê năng suất (gói Pro): chỉ tính công việc trong các danh sách của chính mình
    public class StatsController : AppController
    {
        private const int WeekCount = 8;

        // GET: /Stats
        public ActionResult Index()
        {
            if (!CurrentIsPro)
            {
                return View(new StatsViewModel { Locked = true });
            }

            DateTime now = DateTime.Now, today = now.Date;
            DateTime thisWeek = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            DateTime from = thisWeek.AddDays(-7 * (WeekCount - 1));

            // Ngày hoàn thành trong 8 tuần, gom theo tuần ở bộ nhớ (dữ liệu của một người nên ít)
            var completed = MyTodos
                .Where(t => t.Status == TodoStatus.Done && t.CompletedDate >= from)
                .Select(t => t.CompletedDate.Value)
                .ToList();
            var weeks = new List<WeekCount>();
            for (int i = 0; i < WeekCount; i++)
            {
                DateTime start = from.AddDays(7 * i), end = start.AddDays(7);
                weeks.Add(new WeekCount
                {
                    Start = start,
                    Count = completed.Count(d => d >= start && d < end),
                    IsCurrent = start == thisWeek
                });
            }

            DateTime from30 = today.AddDays(-30);
            var dueDone = MyTodos
                .Where(t => t.Status == TodoStatus.Done && t.CompletedDate >= from30 && t.DueDate != null)
                .Select(t => new { t.DueDate, t.CompletedDate })
                .ToList();

            var openByPriority = MyTodos
                .Where(t => t.Status != TodoStatus.Done)
                .GroupBy(t => t.Priority)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                .ToList();

            var model = new StatsViewModel
            {
                Weeks = weeks,
                DoneThisWeek = weeks[WeekCount - 1].Count,
                DoneLastWeek = weeks[WeekCount - 2].Count,
                OverdueCount = MyTodos.Count(t => t.Status != TodoStatus.Done && t.DueDate < now),
                DoneWithDue30 = dueDone.Count,
                OnTime30 = dueDone.Count(t => t.CompletedDate <= t.DueDate),
                Categories = db.GetCategorySummaries(CurrentAccountId).OrderByDescending(c => c.Total).ToList(),
                OpenByPriority = TodoPriority.All
                    .Select(p => new KeyValuePair<string, int>(p, openByPriority.Where(x => x.Priority == p).Select(x => x.Count).FirstOrDefault()))
                    .ToList()
            };
            return View(model);
        }
    }
}
