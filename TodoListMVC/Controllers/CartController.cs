using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Giỏ hàng (lưu trong Session)
    public class CartController : AppController
    {
        // GET: /Cart
        public ActionResult Index()
        {
            return View(LoadCart());
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int productId, int quantity = 1, bool buyNow = false, string returnUrl = null)
        {
            Product product = db.Products.FirstOrDefault(p => p.ProductId == productId && p.IsActive);
            if (product == null)
            {
                return HttpNotFound();
            }

            ShoppingCart cart = ShoppingCart.Get(Session);
            CartItem item = cart.Find(productId);
            int inCart = item != null ? item.Quantity : 0;
            int canAdd = Math.Min(product.Stock, ShoppingCart.MaxQuantity) - inCart;

            if (product.Stock <= 0)
            {
                SetError("\"" + product.ProductName + "\" đã hết hàng.");
            }
            else if (canAdd <= 0)
            {
                SetError("Giỏ hàng đã có " + inCart + " \"" + product.ProductName + "\", bằng số lượng còn lại trong kho.");
            }
            else
            {
                int wanted = Math.Max(1, quantity);
                int added = Math.Min(wanted, canAdd);
                cart.Add(product, added);
                SetSuccess(added < wanted
                    ? "Kho chỉ còn đủ để thêm " + added + " \"" + product.ProductName + "\" vào giỏ hàng."
                    : "Đã thêm " + added + " \"" + product.ProductName + "\" vào giỏ hàng.");
                if (buyNow)
                {
                    return RedirectToAction("Checkout", "Order");
                }
            }
            return RedirectToLocal(returnUrl, "Index");
        }

        // POST: /Cart/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int productId, int quantity)
        {
            ShoppingCart cart = ShoppingCart.Get(Session);
            if (cart.Find(productId) != null)
            {
                Product product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                int max = product != null ? Math.Min(product.Stock, ShoppingCart.MaxQuantity) : 0;
                cart.SetQuantity(productId, Math.Min(quantity, max));
                SetSuccess(quantity > max && max > 0
                    ? "Kho chỉ còn " + max + " sản phẩm, số lượng đã được đặt bằng " + max + "."
                    : "Đã cập nhật giỏ hàng.");
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int productId)
        {
            ShoppingCart cart = ShoppingCart.Get(Session);
            CartItem item = cart.Find(productId);
            if (item != null)
            {
                cart.Remove(productId);
                SetSuccess("Đã bỏ \"" + item.ProductName + "\" khỏi giỏ hàng.");
            }
            return RedirectToAction("Index");
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clear()
        {
            ShoppingCart.Get(Session).Clear();
            SetSuccess("Đã xóa hết sản phẩm trong giỏ hàng.");
            return RedirectToAction("Index");
        }
    }
}
