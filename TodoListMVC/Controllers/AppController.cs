using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;

namespace TodoListMVC.Controllers
{
    public abstract class AppController : Controller
    {
        protected readonly TodoListDBContext db = new TodoListDBContext();

        protected int CurrentAccountId
        {
            get
            {
                object id = Session[SessionKeys.AccountId];
                return id is int ? (int)id : 0;
            }
        }

        protected IQueryable<Category> MyCategories
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.Categories.Where(c => c.AccountId == accountId);
            }
        }

        protected IQueryable<TodoItem> MyTodos
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.TodoItems.Where(t => t.Category.AccountId == accountId);
            }
        }

        // Danh sách của tôi + danh sách người khác chia sẻ cho tôi (chủ còn dùng Pro)
        protected IQueryable<Category> AccessibleCategories
        {
            get { return db.Categories.AccessibleBy(CurrentAccountId, DateTime.Now); }
        }

        protected IQueryable<Category> SharedWithMe
        {
            get { return db.Categories.SharedWith(CurrentAccountId, DateTime.Now); }
        }

        // Công việc tôi xem và sửa được, gồm cả công việc trong danh sách được chia sẻ
        protected IQueryable<TodoItem> AccessibleTodos
        {
            get { return db.TodoItems.AccessibleBy(CurrentAccountId, DateTime.Now); }
        }

        protected bool CurrentIsPro
        {
            get { return ProHelper.IsPro(db, CurrentAccountId); }
        }

        // Quyền lợi Pro trong một danh sách (việc con không giới hạn, việc lặp lại) tính theo chủ danh sách
        protected bool ListOwnerIsPro(int categoryId)
        {
            int ownerId = db.Categories.Where(c => c.CategoryId == categoryId).Select(c => c.AccountId).FirstOrDefault();
            return ownerId > 0 && ProHelper.IsPro(db, ownerId);
        }

        protected void SetSuccess(string message)
        {
            TempData["Success"] = message;
        }

        protected void SetError(string message)
        {
            TempData["Error"] = message;
        }

        protected ActionResult RedirectToLocal(string returnUrl, string fallbackAction, string fallbackController = null)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return fallbackController == null ? RedirectToAction(fallbackAction) : RedirectToAction(fallbackAction, fallbackController);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
