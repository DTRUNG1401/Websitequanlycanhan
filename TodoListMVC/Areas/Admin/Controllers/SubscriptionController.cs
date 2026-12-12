using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    // Xác nhận hoặc từ chối đăng ký gói Pro
    public class SubscriptionController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/Subscription?filter=cho-xac-nhan&keyword=...&page=1
        public ActionResult Index(string filter, string keyword, int page = 1)
        {
            if (!SubscriptionFilters.IsValid(filter))
            {
                filter = null;
            }
            DateTime now = DateTime.Now;

            IQueryable<Subscription> subscriptions = db.Subscriptions;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Tìm theo mã đăng ký (VD: DK00002 hoặc 2), tên đăng nhập, họ tên
                string kw = keyword.Trim();
                string digits = kw.ToUpper().StartsWith("DK") ? kw.Substring(2) : kw;
                int subscriptionId;
                bool isId = int.TryParse(digits, out subscriptionId);
                subscriptions = subscriptions.Where(s => (isId && s.SubscriptionId == subscriptionId)
                    || s.Account.Username.Contains(kw) || s.Account.FullName.Contains(kw));
            }

            var counts = SubscriptionFilters.Tabs.ToDictionary(t => t[0], t => subscriptions.ApplyFilter(t[0], now).Count());
            counts[string.Empty] = subscriptions.Count();

            var rows = subscriptions.ApplyFilter(filter, now)
                .Include(s => s.Account)
                .Include(s => s.ServicePlan)
                .OrderByDescending(s => s.RegisterDate)
                .ThenByDescending(s => s.SubscriptionId);

            var model = new AdminSubscriptionListViewModel
            {
                Now = now,
                Filter = filter,
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Counts = counts,
                Subscriptions = new PagedList<Subscription>(rows, page, PageSize)
            };
            return View(model);
        }

        // POST: /Admin/Subscription/Confirm/2 - Đã nhận tiền, kích hoạt gói
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirm(int id, string returnUrl)
        {
            Subscription subscription = db.Subscriptions.Include(s => s.Account).FirstOrDefault(s => s.SubscriptionId == id);
            if (subscription == null)
            {
                return HttpNotFound();
            }

            string code = DisplayHelper.SubscriptionCode(subscription.SubscriptionId);
            if (subscription.Status != SubscriptionStatus.Pending)
            {
                SetError("Đăng ký " + code + " đã được xử lý trước đó.");
                return RedirectToLocal(returnUrl, "Index");
            }

            // Đang còn hạn Pro thì gói mới nối tiếp sau ngày hết hạn, không bị mất ngày
            DateTime start = ProHelper.NextStartDate(db, subscription.AccountId, DateTime.Now);
            subscription.StartDate = start;
            subscription.EndDate = start.AddMonths(subscription.Months);
            subscription.Status = SubscriptionStatus.Confirmed;
            db.SaveChanges();

            SetSuccess("Đã xác nhận " + code + " của " + subscription.Account.Username + ": Pro từ "
                + DisplayHelper.FormatDate(start) + " đến " + DisplayHelper.FormatDate(subscription.EndDate.Value) + ".");
            return RedirectToLocal(returnUrl, "Index");
        }

        // POST: /Admin/Subscription/Reject/2 - Không nhận được tiền
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reject(int id, string returnUrl)
        {
            Subscription subscription = db.Subscriptions.FirstOrDefault(s => s.SubscriptionId == id);
            if (subscription == null)
            {
                return HttpNotFound();
            }

            string code = DisplayHelper.SubscriptionCode(subscription.SubscriptionId);
            if (subscription.Status != SubscriptionStatus.Pending)
            {
                SetError("Đăng ký " + code + " đã được xử lý trước đó.");
                return RedirectToLocal(returnUrl, "Index");
            }

            subscription.Status = SubscriptionStatus.Cancelled;
            db.SaveChanges();
            SetSuccess("Đã từ chối đăng ký " + code + ".");
            return RedirectToLocal(returnUrl, "Index");
        }
    }
}
