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
    public class CategoryController : AppController
    {
        // GET: /Category - Các danh sách của tôi kèm tiến độ
        public ActionResult Index()
        {
            ViewBag.IsPro = CurrentIsPro;
            ViewBag.Shared = db.GetSharedSummaries(CurrentAccountId);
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

        // GET: /Category/Share/5 - Chủ danh sách xem và mời người dùng chung
        public ActionResult Share(int id)
        {
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(BuildShareModel(category, null));
        }

        // POST: /Category/Share/5 - Mời theo tên đăng nhập hoặc email
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Share(int id, string invite)
        {
            Category category = MyCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return HttpNotFound();
            }

            var model = BuildShareModel(category, invite);
            if (!model.CanShare)
            {
                SetError("Chia sẻ danh sách là quyền lợi của gói Pro.");
                return RedirectToAction("Share", new { id });
            }
            if (string.IsNullOrWhiteSpace(invite))
            {
                ModelState.AddModelError("Invite", "Vui lòng nhập tên đăng nhập hoặc email.");
            }
            else if (invite.Trim().Length > 100)
            {
                ModelState.AddModelError("Invite", "Tối đa 100 ký tự.");
            }
            else if (model.IsFull)
            {
                ModelState.AddModelError("Invite", "Mỗi danh sách chia sẻ được cho tối đa " + ShareHelper.MaxMembers + " người.");
            }

            Account friend = null;
            if (ModelState.IsValid)
            {
                string key = invite.Trim();
                friend = db.Accounts.FirstOrDefault(a => a.Username == key || a.Email == key);
                if (friend == null)
                {
                    ModelState.AddModelError("Invite", "Không tìm thấy tài khoản \"" + key + "\".");
                }
                else if (friend.AccountId == CurrentAccountId)
                {
                    ModelState.AddModelError("Invite", "Đây là tài khoản của bạn.");
                }
                else if (friend.IsLocked)
                {
                    ModelState.AddModelError("Invite", "Tài khoản này đang bị khóa.");
                }
                else if (model.Members.Any(m => m.Username == friend.Username))
                {
                    ModelState.AddModelError("Invite", "Bạn đã chia sẻ danh sách này với " + friend.FullName + ".");
                }
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            db.CategoryShares.Add(new CategoryShare { CategoryId = id, AccountId = friend.AccountId, SharedDate = DateTime.Now });
            db.SaveChanges();

            SetSuccess("Đã chia sẻ \"" + category.CategoryName + "\" với " + friend.FullName + ".");
            return RedirectToAction("Share", new { id });
        }

        // POST: /Category/Unshare/3 - Chủ danh sách bỏ chia sẻ với một người
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Unshare(int id)
        {
            int accountId = CurrentAccountId;
            CategoryShare share = db.CategoryShares.Include(s => s.Account)
                .FirstOrDefault(s => s.CategoryShareId == id && s.Category.AccountId == accountId);
            if (share == null)
            {
                return HttpNotFound();
            }

            int categoryId = share.CategoryId;
            string name = share.Account.FullName;
            db.CategoryShares.Remove(share);
            db.SaveChanges();

            SetSuccess("Đã bỏ chia sẻ với " + name + ".");
            return RedirectToAction("Share", new { id = categoryId });
        }

        // POST: /Category/Leave/9 - Người được chia sẻ tự rời danh sách
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Leave(int id)
        {
            int accountId = CurrentAccountId;
            CategoryShare share = db.CategoryShares.Include(s => s.Category)
                .FirstOrDefault(s => s.CategoryId == id && s.AccountId == accountId);
            if (share == null)
            {
                return HttpNotFound();
            }

            string name = share.Category.CategoryName;
            db.CategoryShares.Remove(share);
            db.SaveChanges();

            SetSuccess("Bạn đã rời danh sách \"" + name + "\".");
            return RedirectToAction("Index", "Todo");
        }

        [ChildActionOnly]
        public ActionResult Sidebar(string active)
        {
            var model = new SidebarViewModel { Active = active, Categories = new List<CategorySummary>(), SharedCategories = new List<CategorySummary>() };
            try
            {
                if (CurrentAccountId > 0)
                {
                    DateTime now = DateTime.Now, today = now.Date, tomorrow = today.AddDays(1);
                    model.Categories = db.GetCategorySummaries(CurrentAccountId);
                    model.SharedCategories = db.GetSharedSummaries(CurrentAccountId);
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
                MemberCount = db.CategoryShares.Count(s => s.CategoryId == id),
                MoveToCategoryId = moveTo,
                OtherCategories = new SelectList(others, "CategoryId", "CategoryName", moveTo)
            };
        }

        private ShareViewModel BuildShareModel(Category category, string invite)
        {
            int id = category.CategoryId;
            return new ShareViewModel
            {
                Category = category,
                Invite = invite,
                CanShare = CurrentIsPro,
                Members = db.CategoryShares
                    .Where(s => s.CategoryId == id)
                    .OrderBy(s => s.SharedDate)
                    .Select(s => new ShareMember
                    {
                        CategoryShareId = s.CategoryShareId,
                        Username = s.Account.Username,
                        FullName = s.Account.FullName,
                        SharedDate = s.SharedDate
                    })
                    .ToList()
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
