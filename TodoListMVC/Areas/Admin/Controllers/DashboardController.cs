using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        // GET: /Admin - Số liệu toàn hệ thống
        public ActionResult Index()
        {
            DateTime now = DateTime.Now;
            DateTime from = now.Date.AddDays(-6);

            var created = db.TodoItems
                .Where(t => t.CreatedDate >= from)
                .GroupBy(t => DbFunctions.TruncateTime(t.CreatedDate))
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToList();
            var completed = db.TodoItems
                .Where(t => t.CompletedDate >= from)
                .GroupBy(t => DbFunctions.TruncateTime(t.CompletedDate))
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToList();

            var activity = new List<DailyActivity>();
            for (int i = 0; i < 7; i++)
            {
                DateTime day = from.AddDays(i);
                activity.Add(new DailyActivity
                {
                    Date = day,
                    Created = created.Where(c => c.Day == day).Select(c => c.Count).FirstOrDefault(),
                    Completed = completed.Where(c => c.Day == day).Select(c => c.Count).FirstOrDefault()
                });
            }

            DateTime newFrom = now.AddDays(-7);
            var model = new AdminDashboardViewModel
            {
                TotalAccounts = db.Accounts.Count(),
                AdminAccounts = db.Accounts.Count(a => a.IsAdmin),
                LockedAccounts = db.Accounts.Count(a => a.IsLocked),
                NewAccounts7Days = db.Accounts.Count(a => a.CreatedDate >= newFrom),
                TotalTodos = db.TodoItems.Count(),
                DoneTodos = db.TodoItems.Count(t => t.Status == TodoStatus.Done),
                OverdueTodos = db.TodoItems.Count(t => t.Status != TodoStatus.Done && t.DueDate < now),
                NewestAccounts = db.Accounts.OrderByDescending(a => a.CreatedDate).ThenByDescending(a => a.AccountId).Take(5).ToList(),
                Activity = activity,
                PendingOrders = db.ShopOrders.Count(o => o.Status == OrderStatus.Pending),
                ShippingOrders = db.ShopOrders.Count(o => o.Status == OrderStatus.Shipping),
                DeliveredOrders = db.ShopOrders.Count(o => o.Status == OrderStatus.Delivered),
                Revenue = db.ShopOrders.Where(o => o.Status == OrderStatus.Delivered).Sum(o => (decimal?)o.TotalAmount) ?? 0,
                ActiveProducts = db.Products.Count(p => p.IsActive && p.Stock > 0),
                OutOfStockProducts = db.Products.Count(p => p.IsActive && p.Stock == 0),
                NewestOrders = db.ShopOrders.Include(o => o.Account).OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId).Take(5).ToList(),
                ProAccounts = db.Subscriptions.ActiveAt(now).Select(s => s.AccountId).Distinct().Count(),
                PendingSubscriptions = db.Subscriptions.Count(s => s.Status == SubscriptionStatus.Pending),
                ServiceRevenue = db.Subscriptions.Where(s => s.Status == SubscriptionStatus.Confirmed).Sum(s => (decimal?)s.Price) ?? 0,
                WaitingTickets = db.SupportTickets.Count(t => t.Status == TicketStatus.Waiting),
                PriorityTickets = db.SupportTickets.Count(t => t.Status == TicketStatus.Waiting && t.IsPriority)
            };
            return View(model);
        }
    }
}
