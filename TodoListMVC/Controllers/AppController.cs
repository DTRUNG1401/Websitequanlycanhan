using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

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

        protected IQueryable<ShopOrder> MyOrders
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.ShopOrders.Where(o => o.AccountId == accountId);
            }
        }

        protected bool CurrentIsPro
        {
            get { return ProHelper.IsPro(db, CurrentAccountId); }
        }

        // Lấy giỏ hàng trong Session, đối chiếu với database rồi tạo dữ liệu hiển thị
        protected CartViewModel LoadCart()
        {
            ShoppingCart cart = ShoppingCart.Get(Session);
            var ids = cart.Items.Select(i => i.ProductId).ToList();
            var products = db.Products.Where(p => ids.Contains(p.ProductId)).ToList();
            var notices = cart.Refresh(products);
            bool isPro = cart.Items.Count > 0 && CurrentIsPro;

            return new CartViewModel
            {
                Notices = notices,
                Lines = cart.Items.Select(i => new CartLineViewModel
                {
                    Item = i,
                    MaxQuantity = Math.Min(products.First(p => p.ProductId == i.ProductId).Stock, ShoppingCart.MaxQuantity)
                }).ToList(),
                TotalQuantity = cart.TotalQuantity,
                TotalAmount = cart.TotalAmount,
                IsPro = isPro,
                Discount = isPro ? ProHelper.DiscountOf(cart.TotalAmount) : 0
            };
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
