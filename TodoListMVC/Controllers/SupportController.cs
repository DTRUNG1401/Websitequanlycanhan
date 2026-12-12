using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Yêu cầu hỗ trợ của người dùng đang đăng nhập
    public class SupportController : AppController
    {
        private const int PageSize = 10;
        private const int MaxWaiting = 5;

        // GET: /Support?status=...&page=2
        public ActionResult Index(string status, int page = 1)
        {
            if (!TicketStatus.All.Contains(status))
            {
                status = null;
            }

            var counts = MyTickets.GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Status, x => x.Count);
            counts[string.Empty] = counts.Values.Sum();

            IQueryable<SupportTicket> tickets = MyTickets;
            if (status != null)
            {
                tickets = tickets.Where(t => t.Status == status);
            }

            var model = new TicketListViewModel
            {
                Status = status,
                Counts = counts,
                IsPro = CurrentIsPro,
                Tickets = new PagedList<SupportTicket>(tickets.OrderByDescending(t => t.CreatedDate).ThenByDescending(t => t.TicketId), page, PageSize)
            };
            return View(model);
        }

        // GET: /Support/Create
        public ActionResult Create()
        {
            return View(new TicketFormViewModel { IsPro = CurrentIsPro });
        }

        // POST: /Support/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TicketFormViewModel model)
        {
            bool isPro = CurrentIsPro;
            model.IsPro = isPro;
            if (MyTickets.Count(t => t.Status == TicketStatus.Waiting) >= MaxWaiting)
            {
                ModelState.AddModelError("", "Bạn đang có " + MaxWaiting + " yêu cầu chờ trả lời. Vui lòng chờ được trả lời trước khi gửi thêm.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Tài khoản Pro được đánh dấu ưu tiên để quản trị viên trả lời trước
            var ticket = new SupportTicket
            {
                AccountId = CurrentAccountId,
                Subject = model.Subject.Trim(),
                Content = model.Content.Trim(),
                IsPriority = isPro,
                Status = TicketStatus.Waiting,
                CreatedDate = DateTime.Now
            };
            db.SupportTickets.Add(ticket);
            db.SaveChanges();

            SetSuccess("Đã gửi yêu cầu " + DisplayHelper.TicketCode(ticket.TicketId) + ". Quản trị viên sẽ trả lời tại trang này.");
            return RedirectToAction("Details", new { id = ticket.TicketId });
        }

        // GET: /Support/Details/3
        public ActionResult Details(int id)
        {
            SupportTicket ticket = MyTickets.FirstOrDefault(t => t.TicketId == id);
            if (ticket == null)
            {
                return HttpNotFound();
            }
            return View(ticket);
        }

        // POST: /Support/Close/3 - Người dùng đóng yêu cầu khi đã được giải quyết
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Close(int id)
        {
            SupportTicket ticket = MyTickets.FirstOrDefault(t => t.TicketId == id);
            if (ticket == null)
            {
                return HttpNotFound();
            }
            if (ticket.Status != TicketStatus.Closed)
            {
                ticket.Status = TicketStatus.Closed;
                db.SaveChanges();
                SetSuccess("Đã đóng yêu cầu " + DisplayHelper.TicketCode(ticket.TicketId) + ".");
            }
            return RedirectToAction("Details", new { id });
        }

        private IQueryable<SupportTicket> MyTickets
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.SupportTickets.Where(t => t.AccountId == accountId);
            }
        }
    }
}
