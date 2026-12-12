using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    public class OrderController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/Order?status=...&keyword=...&page=1
        public ActionResult Index(string status, string keyword, int page = 1)
        {
            if (!OrderStatus.All.Contains(status))
            {
                status = null;
            }

            IQueryable<ShopOrder> orders = db.ShopOrders;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                // Tìm theo mã đơn (VD: DH00002 hoặc 2), tên người nhận, số điện thoại, tên đăng nhập
                string digits = kw.ToUpper().StartsWith("DH") ? kw.Substring(2) : kw;
                int orderId;
                bool isId = int.TryParse(digits, out orderId);
                orders = orders.Where(o => (isId && o.OrderId == orderId)
                    || o.ReceiverName.Contains(kw) || o.Phone.Contains(kw) || o.Account.Username.Contains(kw));
            }

            var counts = orders.GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Status, x => x.Count);
            counts[string.Empty] = counts.Values.Sum();

            if (status != null)
            {
                orders = orders.Where(o => o.Status == status);
            }

            var rows = orders
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Select(o => new AdminOrderRow
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    Username = o.Account.Username,
                    ReceiverName = o.ReceiverName,
                    Phone = o.Phone,
                    ItemCount = o.OrderDetails.Sum(d => (int?)d.Quantity) ?? 0,
                    TotalAmount = o.TotalAmount,
                    PaymentMethod = o.PaymentMethod,
                    Status = o.Status
                });

            var model = new AdminOrderListViewModel
            {
                Status = status,
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Counts = counts,
                Orders = new PagedList<AdminOrderRow>(rows, page, PageSize)
            };
            return View(model);
        }

        // GET: /Admin/Order/Details/5
        public ActionResult Details(int id)
        {
            ShopOrder order = db.ShopOrders
                .Include(o => o.Account)
                .Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: /Admin/Order/UpdateStatus/5 - Chuyển trạng thái đơn hàng theo thứ tự cho phép
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            ShopOrder order = db.ShopOrders
                .Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return HttpNotFound();
            }

            string code = DisplayHelper.OrderCode(order.OrderId);
            if (!OrderStatus.NextOf(order.Status).Contains(status))
            {
                SetError("Không thể chuyển đơn " + code + " từ \"" + order.Status + "\" sang \"" + status + "\".");
                return RedirectToAction("Details", new { id });
            }

            if (status == OrderStatus.Cancelled)
            {
                OrderHelper.Cancel(order);
            }
            else
            {
                order.Status = status;
            }
            db.SaveChanges();
            SetSuccess("Đơn " + code + " đã chuyển sang \"" + order.Status + "\".");
            return RedirectToAction("Details", new { id });
        }
    }
}
