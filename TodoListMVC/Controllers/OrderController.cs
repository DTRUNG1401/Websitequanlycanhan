using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Đặt hàng và xem đơn hàng của người dùng đang đăng nhập
    public class OrderController : AppController
    {
        private const int PageSize = 10;

        // GET: /Order/Checkout
        public ActionResult Checkout()
        {
            CartViewModel cart = LoadCart();
            if (cart.IsEmpty)
            {
                SetError("Giỏ hàng đang trống. Hãy chọn sản phẩm trước khi đặt hàng.");
                return RedirectToAction("Index", "Shop");
            }

            // Điền sẵn thông tin giao hàng của đơn gần nhất
            ShopOrder last = MyOrders.OrderByDescending(o => o.OrderDate).FirstOrDefault();
            var model = new CheckoutViewModel { PaymentMethod = PaymentMethods.Cod, Cart = cart };
            if (last != null)
            {
                model.ReceiverName = last.ReceiverName;
                model.Phone = last.Phone;
                model.Address = last.Address;
            }
            else
            {
                model.ReceiverName = Session[SessionKeys.FullName] as string;
            }
            return View(model);
        }

        // POST: /Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutViewModel model)
        {
            model.Cart = LoadCart();
            if (model.Cart.IsEmpty)
            {
                SetError("Giỏ hàng đang trống. Hãy chọn sản phẩm trước khi đặt hàng.");
                return RedirectToAction("Index", "Shop");
            }
            if (model.Cart.Notices.Count > 0)
            {
                ModelState.AddModelError("", "Giỏ hàng vừa thay đổi. Vui lòng xem lại trước khi đặt hàng.");
            }
            if (!string.IsNullOrEmpty(model.PaymentMethod) && !PaymentMethods.All.Contains(model.PaymentMethod))
            {
                ModelState.AddModelError("PaymentMethod", "Cách thanh toán không hợp lệ.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ShoppingCart cart = ShoppingCart.Get(Session);
            var ids = cart.Items.Select(i => i.ProductId).ToList();
            var products = db.Products.Where(p => ids.Contains(p.ProductId)).ToList();

            var order = new ShopOrder
            {
                AccountId = CurrentAccountId,
                OrderDate = DateTime.Now,
                ReceiverName = model.ReceiverName.Trim(),
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim(),
                Note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim(),
                PaymentMethod = model.PaymentMethod,
                Status = OrderStatus.Pending
            };
            foreach (var item in cart.Items)
            {
                // Lấy giá trong database, không tin giá gửi từ trình duyệt
                Product product = products.First(p => p.ProductId == item.ProductId);
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
                product.Stock -= item.Quantity;
            }
            // Tài khoản Pro được giảm giá, TotalAmount là số tiền phải trả
            decimal subTotal = order.OrderDetails.Sum(d => d.UnitPrice * d.Quantity);
            order.DiscountAmount = model.Cart.IsPro ? ProHelper.DiscountOf(subTotal) : 0;
            order.TotalAmount = subTotal - order.DiscountAmount;
            db.ShopOrders.Add(order);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                // Ví dụ: hai người cùng mua món cuối cùng, tồn kho bị âm nên CHECK báo lỗi
                System.Diagnostics.Trace.TraceError("[TodoListMVC] Checkout: " + ex.Message);
                SetError("Không đặt được hàng vì có sản phẩm vừa hết. Vui lòng kiểm tra lại giỏ hàng.");
                return RedirectToAction("Index", "Cart");
            }

            cart.Clear();
            SetSuccess("Đặt hàng thành công! Mã đơn hàng của bạn là " + DisplayHelper.OrderCode(order.OrderId) + ".");
            return RedirectToAction("Details", new { id = order.OrderId });
        }

        // GET: /Order?status=...&page=2
        public ActionResult Index(string status, int page = 1)
        {
            if (!OrderStatus.All.Contains(status))
            {
                status = null;
            }

            var counts = MyOrders.GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Status, x => x.Count);
            counts[string.Empty] = counts.Values.Sum();

            IQueryable<ShopOrder> orders = MyOrders.Include(o => o.OrderDetails.Select(d => d.Product));
            if (status != null)
            {
                orders = orders.Where(o => o.Status == status);
            }

            var model = new MyOrderListViewModel
            {
                Status = status,
                Counts = counts,
                Orders = new PagedList<ShopOrder>(orders.OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId), page, PageSize)
            };
            return View(model);
        }

        // GET: /Order/Details/5
        public ActionResult Details(int id)
        {
            ShopOrder order = MyOrders.Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: /Order/Cancel/5 - Chỉ hủy được khi đơn còn chờ xác nhận
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            ShopOrder order = MyOrders.Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return HttpNotFound();
            }
            if (order.Status != OrderStatus.Pending)
            {
                SetError("Đơn hàng đã được xác nhận nên không thể hủy. Vui lòng liên hệ cửa hàng.");
                return RedirectToAction("Details", new { id });
            }

            OrderHelper.Cancel(order);
            db.SaveChanges();
            SetSuccess("Đã hủy đơn hàng " + DisplayHelper.OrderCode(order.OrderId) + ".");
            return RedirectToAction("Details", new { id });
        }
    }
}
