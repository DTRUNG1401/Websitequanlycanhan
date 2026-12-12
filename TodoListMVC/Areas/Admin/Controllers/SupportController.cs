using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    // Trả lời yêu cầu hỗ trợ của người dùng
    public class SupportController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/Support?status=...&keyword=...&page=1
        public ActionResult Index(string status, string keyword, int page = 1)
        {
            if (!TicketStatus.All.Contains(status))
            {
                status = null;
            }

            IQueryable<SupportTicket> tickets = db.SupportTickets;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Tìm theo mã (VD: HT00003 hoặc 3), tiêu đề, tên đăng nhập
                string kw = keyword.Trim();
                string digits = kw.ToUpper().StartsWith("HT") ? kw.Substring(2) : kw;
                int ticketId;
                bool isId = int.TryParse(digits, out ticketId);
                tickets = tickets.Where(t => (isId && t.TicketId == ticketId)
                    || t.Subject.Contains(kw) || t.Account.Username.Contains(kw));
            }

            var counts = tickets.GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Status, x => x.Count);
            counts[string.Empty] = counts.Values.Sum();

            if (status != null)
            {
                tickets = tickets.Where(t => t.Status == status);
            }

            // Yêu cầu chờ trả lời lên đầu, trong đó yêu cầu ưu tiên (tài khoản Pro) đứng trước
            var rows = tickets.Include(t => t.Account)
                .OrderByDescending(t => t.Status == TicketStatus.Waiting)
                .ThenByDescending(t => t.IsPriority)
                .ThenByDescending(t => t.CreatedDate)
                .ThenByDescending(t => t.TicketId);

            var model = new AdminTicketListViewModel
            {
                Status = status,
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Counts = counts,
                Tickets = new PagedList<SupportTicket>(rows, page, PageSize)
            };
            return View(model);
        }

        // GET: /Admin/Support/Details/3
        public ActionResult Details(int id)
        {
            SupportTicket ticket = FindTicket(id);
            if (ticket == null)
            {
                return HttpNotFound();
            }
            return View(new AdminTicketViewModel { Ticket = ticket, Reply = ticket.Reply });
        }

        // POST: /Admin/Support/Reply/3 - Trả lời (hoặc sửa câu trả lời)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reply(int id, AdminTicketViewModel model)
        {
            SupportTicket ticket = FindTicket(id);
            if (ticket == null)
            {
                return HttpNotFound();
            }
            model.Ticket = ticket;

            string code = DisplayHelper.TicketCode(ticket.TicketId);
            if (ticket.Status == TicketStatus.Closed)
            {
                SetError("Yêu cầu " + code + " đã đóng, không trả lời thêm được.");
                return RedirectToAction("Details", new { id });
            }
            if (!ModelState.IsValid)
            {
                return View("Details", model);
            }

            ticket.Reply = model.Reply.Trim();
            ticket.ReplyDate = DateTime.Now;
            ticket.Status = TicketStatus.Answered;
            db.SaveChanges();

            SetSuccess("Đã trả lời yêu cầu " + code + " của " + ticket.Account.Username + ".");
            return RedirectToAction("Details", new { id });
        }

        // POST: /Admin/Support/Close/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Close(int id)
        {
            SupportTicket ticket = db.SupportTickets.FirstOrDefault(t => t.TicketId == id);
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

        private SupportTicket FindTicket(int id)
        {
            return db.SupportTickets.Include(t => t.Account).FirstOrDefault(t => t.TicketId == id);
        }
    }
}
