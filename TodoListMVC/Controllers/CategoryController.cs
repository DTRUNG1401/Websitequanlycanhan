using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    public class CategoryController : AppController
    {
        // GET: /Category - Các danh sách của tôi kèm tiến độ
        public ActionResult Index()
        {
            ViewBag.IsPro = CurrentIsPro;
            return View(db.GetCategorySummaries(CurrentAccountId));
        }

        // GET: /Category/Create
        public ActionResult Create()
        {
            if (ReachedFreeLimit())
            {
                return LimitReached();
            }

            // Gợi ý màu chưa dùng
            var used = MyCategories.Select(c => c.Color).ToList();
            string color = CategoryColors.All.Select(c => c[0]).FirstOrDefault(c => !used.Contains(c)) ?? CategoryColors.Default;
            return View(new CategoryFormViewModel { Color = color });
        }

        // POST: /Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CategoryFormViewModel model)
        {
            model.CategoryId = 0;
            if (ReachedFreeLimit())
            {
                return LimitReached();
            }
            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = new Category
            {
                AccountId = CurrentAccountId,
                CategoryName = model.CategoryName.Trim(),
                Color = model.Color,
                CreatedDate = DateTime.Now
            };
            db.Categories.Add(category);
            db.SaveChanges();

            SetSuccess("Đã tạo danh sách \"" + category.CategoryName + "\".");
            return RedirectToAction("Index", "Todo", new { id = category.CategoryId });
        }

        // GET: /Category/Edit/5
        public ActionResult Edit(int id)
        {
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(new CategoryFormViewModel { CategoryId = category.CategoryId, CategoryName = category.CategoryName, Color = category.Color });
        }

        // POST: /Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CategoryFormViewModel model)
        {
            int categoryId = model.CategoryId;
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category == null)
            {
                return HttpNotFound();
            }

            ValidateForm(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            category.CategoryName = model.CategoryName.Trim();
            category.Color = model.Color;
            db.SaveChanges();

            SetSuccess("Đã cập nhật danh sách \"" + category.CategoryName + "\".");
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(BuildDeleteModel(category, null));
        }

        // POST: /Category/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, string option, int? moveToCategoryId)
        {
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return HttpNotFound();
            }

            var model = BuildDeleteModel(category, moveToCategoryId);
            model.Option = option;
            if (!model.CanDelete)
            {
                SetError("Không thể xóa danh sách cuối cùng. Phải còn ít nhất một danh sách để chứa công việc.");
                return RedirectToAction("Index");
            }

            string name = category.CategoryName;
            if (model.TodoCount > 0 && option == "move")
            {
                Category target = moveToCategoryId.HasValue
                    ? MyCategories.FirstOrDefault(c => c.CategoryId == moveToCategoryId.Value && c.CategoryId != id)
                    : null;
                if (target == null)
                {
                    ModelState.AddModelError("MoveToCategoryId", "Vui lòng chọn danh sách sẽ nhận các công việc.");
                    return View(model);
                }

                using (var transaction = db.Database.BeginTransaction())
                {
                    foreach (var todo in db.TodoItems.Where(t => t.CategoryId == id).ToList())
                    {
                        todo.CategoryId = target.CategoryId;
                    }
                    db.SaveChanges();

                    db.Categories.Remove(category);
                    db.SaveChanges();
                    transaction.Commit();
                }
                SetSuccess("Đã xóa danh sách \"" + name + "\" và chuyển " + model.TodoCount + " công việc sang \"" + target.CategoryName + "\".");
            }
            else if (model.TodoCount > 0 && option != "delete")
            {
                ModelState.AddModelError("Option", "Vui lòng chọn cách xử lý các công việc trong danh sách.");
                return View(model);
            }
            else
            {
                db.Categories.Remove(category);
                db.SaveChanges();
                SetSuccess(model.TodoCount > 0
                    ? "Đã xóa danh sách \"" + name + "\" cùng " + model.TodoCount + " công việc."
                    : "Đã xóa danh sách \"" + name + "\".");
            }
            return RedirectToAction("Index");
        }

        [ChildActionOnly]
        public ActionResult Sidebar(string active)
        {
            var model = new SidebarViewModel { Active = active, Categories = new List<CategorySummary>() };
            try
            {
                if (CurrentAccountId > 0)
                {
                    DateTime now = DateTime.Now, today = now.Date, tomorrow = today.AddDays(1);
                    model.Categories = db.GetCategorySummaries(CurrentAccountId);
                    model.TodayCount = MyTodos.Count(t => t.Status != TodoStatus.Done && t.DueDate >= today && t.DueDate < tomorrow);
                    model.OverdueCount = MyTodos.Count(t => t.Status != TodoStatus.Done && t.DueDate < now);
                    model.IsPro = CurrentIsPro;
                    int accountId = CurrentAccountId;
                    model.AnsweredTickets = db.SupportTickets.Count(t => t.AccountId == accountId && t.Status == TicketStatus.Answered);
                }
            }
            catch (Exception ex)
            {
                // Không để lỗi kết nối database làm hỏng cả layout
                System.Diagnostics.Trace.TraceError("[TodoListMVC] Sidebar: " + ex.Message);
            }
            model.CartCount = ShoppingCart.CountIn(Session);
            model.IsAdmin = Session[SessionKeys.IsAdmin] is bool && (bool)Session[SessionKeys.IsAdmin];
            return PartialView("_Sidebar", model);
        }

        // Tài khoản miễn phí chỉ tạo được tối đa 5 danh sách
        private bool ReachedFreeLimit()
        {
            return MyCategories.Count() >= ProBenefits.FreeCategoryLimit && !CurrentIsPro;
        }

        private ActionResult LimitReached()
        {
            SetError("Tài khoản miễn phí tạo được tối đa " + ProBenefits.FreeCategoryLimit
                + " danh sách. Hãy gộp bớt danh sách hoặc nâng cấp gói Pro để tạo không giới hạn.");
            return RedirectToAction("Index");
        }

        private CategoryDeleteViewModel BuildDeleteModel(Category category, int? moveTo)
        {
            int id = category.CategoryId;
            var others = MyCategories.Where(c => c.CategoryId != id).OrderBy(c => c.CategoryId).ToList();
            return new CategoryDeleteViewModel
            {
                Category = category,
                TodoCount = db.TodoItems.Count(t => t.CategoryId == id),
                CategoryCount = others.Count + 1,
                MoveToCategoryId = moveTo,
                OtherCategories = new SelectList(others, "CategoryId", "CategoryName", moveTo)
            };
        }

        private void ValidateForm(CategoryFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Color) && !CategoryColors.IsValid(model.Color))
            {
                ModelState.AddModelError("Color", "Màu không hợp lệ.");
            }
            if (!string.IsNullOrWhiteSpace(model.CategoryName))
            {
                string name = model.CategoryName.Trim();
                int id = model.CategoryId;
                if (MyCategories.Any(c => c.CategoryName == name && c.CategoryId != id))
                {
                    ModelState.AddModelError("CategoryName", "Bạn đã có danh sách tên \"" + name + "\".");
                }
            }
        }
    }
}
