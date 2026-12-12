using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Gói Pro: xem bảng giá, đăng ký, theo dõi gói của tôi
    public class ServiceController : AppController
    {
        // GET: /Service
        public ActionResult Index()
        {
            int accountId = CurrentAccountId;
            var plans = db.ServicePlans.Where(p => p.IsActive).OrderBy(p => p.Months).ToList();
            ServicePlan basePlan = plans.FirstOrDefault();

            var cards = plans.Select(p => new PlanCardViewModel
            {
                Plan = p,
                MonthlyPrice = decimal.Floor(p.Price / p.Months),
                SavingPercent = ProHelper.SavingPercent(p, basePlan)
            }).ToList();
            var best = cards.Where(c => c.SavingPercent > 0).OrderByDescending(c => c.SavingPercent).FirstOrDefault();
            if (best != null)
            {
                best.IsBest = true;
            }

            var model = new ServiceIndexViewModel
            {
                Plans = cards,
                ProUntil = ProHelper.ProUntil(db, accountId),
                TrialUntil = ProHelper.TrialUntil(db, accountId, DateTime.Now),
                Pending = MySubscriptions.Include(s => s.ServicePlan)
                    .Where(s => s.Status == SubscriptionStatus.Pending)
                    .OrderByDescending(s => s.RegisterDate)
                    .FirstOrDefault(),
                CategoryCount = MyCategories.Count()
            };
            return View(model);
        }

        // GET: /Service/Register/2
        public ActionResult Register(int id)
        {
            ServicePlan plan = db.ServicePlans.FirstOrDefault(p => p.PlanId == id && p.IsActive);
            if (plan == null)
            {
                return HttpNotFound();
            }
            if (HasPending())
            {
                SetError("Bạn đang có một đăng ký chờ xác nhận. Vui lòng chờ quản trị viên xác nhận hoặc hủy đăng ký đó trước.");
                return RedirectToAction("My");
            }

            return View(new ServiceRegisterViewModel
            {
                Plan = plan,
                ProUntil = ProHelper.ProUntil(db, CurrentAccountId),
                TransferNote = TransferNote()
            });
        }

        // POST: /Service/Register/2
        [HttpPost]
        [ActionName("Register")]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterConfirmed(int id)
        {
            ServicePlan plan = db.ServicePlans.FirstOrDefault(p => p.PlanId == id && p.IsActive);
            if (plan == null)
            {
                return HttpNotFound();
            }
            if (HasPending())
            {
                SetError("Bạn đang có một đăng ký chờ xác nhận. Vui lòng chờ quản trị viên xác nhận hoặc hủy đăng ký đó trước.");
                return RedirectToAction("My");
            }

            // Chép số tháng và giá của gói tại thời điểm đăng ký
            var subscription = new Subscription
            {
                AccountId = CurrentAccountId,
                PlanId = plan.PlanId,
                RegisterDate = DateTime.Now,
                Months = plan.Months,
                Price = plan.Price,
                Status = SubscriptionStatus.Pending
            };
            db.Subscriptions.Add(subscription);
            db.SaveChanges();

            SetSuccess("Đã gửi đăng ký " + plan.PlanName + " (mã " + DisplayHelper.SubscriptionCode(subscription.SubscriptionId)
                + "). Gói Pro sẽ bắt đầu khi quản trị viên xác nhận đã nhận tiền.");
            return RedirectToAction("My");
        }

        // GET: /Service/My - Gói của tôi
        public ActionResult My()
        {
            var model = new MySubscriptionViewModel
            {
                Now = DateTime.Now,
                ProUntil = ProHelper.ProUntil(db, CurrentAccountId),
                TrialUntil = ProHelper.TrialUntil(db, CurrentAccountId, DateTime.Now),
                CategoryCount = MyCategories.Count(),
                TransferNote = TransferNote(),
                Subscriptions = MySubscriptions.Include(s => s.ServicePlan)
                    .OrderByDescending(s => s.RegisterDate)
                    .ThenByDescending(s => s.SubscriptionId)
                    .ToList()
            };
            return View(model);
        }

        // POST: /Service/Cancel/2 - Chỉ hủy được đăng ký còn chờ xác nhận
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            Subscription subscription = MySubscriptions.FirstOrDefault(s => s.SubscriptionId == id);
            if (subscription == null)
            {
                return HttpNotFound();
            }
            if (subscription.Status != SubscriptionStatus.Pending)
            {
                SetError("Đăng ký này đã được xử lý nên không thể hủy. Vui lòng gửi yêu cầu hỗ trợ nếu cần.");
                return RedirectToAction("My");
            }

            subscription.Status = SubscriptionStatus.Cancelled;
            db.SaveChanges();
            SetSuccess("Đã hủy đăng ký " + DisplayHelper.SubscriptionCode(subscription.SubscriptionId) + ".");
            return RedirectToAction("My");
        }

        // Nhãn PRO cạnh tên người dùng trên thanh trên cùng
        [ChildActionOnly]
        public ActionResult Badge()
        {
            bool isPro = false;
            try
            {
                isPro = CurrentAccountId > 0 && CurrentIsPro;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("[TodoListMVC] Badge: " + ex.Message);
            }
            return isPro ? (ActionResult)Content("<span class=\"pro-badge\" title=\"Tài khoản Pro\">PRO</span>") : new EmptyResult();
        }

        private IQueryable<Subscription> MySubscriptions
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.Subscriptions.Where(s => s.AccountId == accountId);
            }
        }

        private bool HasPending()
        {
            return MySubscriptions.Any(s => s.Status == SubscriptionStatus.Pending);
        }

        // Nội dung chuyển khoản: PRO + tên đăng nhập
        private string TransferNote()
        {
            return "PRO " + (Session[SessionKeys.Username] as string);
        }
    }
}
