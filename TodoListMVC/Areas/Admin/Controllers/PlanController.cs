using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    // Bảng giá các gói Pro
    public class PlanController : AdminBaseController
    {
        // GET: /Admin/Plan
        public ActionResult Index()
        {
            DateTime now = DateTime.Now;
            var rows = db.ServicePlans
                .OrderBy(p => p.Months)
                .Select(p => new AdminPlanRow
                {
                    Plan = p,
                    TotalCount = p.Subscriptions.Count(s => s.Status == SubscriptionStatus.Confirmed),
                    ActiveCount = p.Subscriptions.Count(s => s.Status == SubscriptionStatus.Confirmed && s.EndDate > now)
                })
                .ToList();
            return View(rows);
        }

        // GET: /Admin/Plan/Edit/1
        public ActionResult Edit(int id)
        {
            ServicePlan plan = db.ServicePlans.FirstOrDefault(p => p.PlanId == id);
            if (plan == null)
            {
                return HttpNotFound();
            }
            return View(new PlanFormViewModel
            {
                PlanId = plan.PlanId,
                PlanName = plan.PlanName,
                Months = plan.Months,
                Price = plan.Price,
                Description = plan.Description,
                IsActive = plan.IsActive
            });
        }

        // POST: /Admin/Plan/Edit/1 - Đổi giá không ảnh hưởng các đăng ký cũ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PlanFormViewModel model)
        {
            int planId = model.PlanId;
            ServicePlan plan = db.ServicePlans.FirstOrDefault(p => p.PlanId == planId);
            if (plan == null)
            {
                return HttpNotFound();
            }
            model.PlanName = plan.PlanName;
            model.Months = plan.Months;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            plan.Price = decimal.Floor(model.Price.Value);
            plan.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            plan.IsActive = model.IsActive;
            db.SaveChanges();

            SetSuccess("Đã lưu gói \"" + plan.PlanName + "\".");
            return RedirectToAction("Index");
        }
    }
}
