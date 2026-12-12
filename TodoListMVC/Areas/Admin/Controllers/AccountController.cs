using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Areas.Admin.Controllers
{
    public class AccountController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/Account?keyword=...&filter=khoa&page=1
        public ActionResult Index(string keyword, string filter, int page = 1)
        {
            IQueryable<Account> accounts = db.Accounts;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                accounts = accounts.Where(a => a.Username.Contains(kw) || a.FullName.Contains(kw) || a.Email.Contains(kw));
            }
            if (filter == "khoa")
            {
                accounts = accounts.Where(a => a.IsLocked);
            }
            else if (filter == "quan-tri")
            {
                accounts = accounts.Where(a => a.IsAdmin);
            }
            else
            {
                filter = null;
            }

            var rows = accounts
                .OrderByDescending(a => a.CreatedDate)
                .ThenByDescending(a => a.AccountId)
                .Select(a => new AccountRow
                {
                    AccountId = a.AccountId,
                    Username = a.Username,
                    FullName = a.FullName,
                    Email = a.Email,
                    IsAdmin = a.IsAdmin,
                    IsLocked = a.IsLocked,
                    CreatedDate = a.CreatedDate,
                    CategoryCount = a.Categories.Count(),
                    TodoCount = a.Categories.SelectMany(c => c.TodoItems).Count(),
                    DoneCount = a.Categories.SelectMany(c => c.TodoItems).Count(t => t.Status == TodoStatus.Done)
                });

            var model = new AdminAccountListViewModel
            {
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Filter = filter,
                Accounts = new PagedList<AccountRow>(rows, page, PageSize),
                TotalCount = db.Accounts.Count(),
                LockedCount = db.Accounts.Count(a => a.IsLocked),
                AdminCount = db.Accounts.Count(a => a.IsAdmin)
            };
            ViewBag.CurrentAccountId = CurrentAccountId;
            return View(model);
        }

        // POST: /Admin/Account/ToggleLock/5 - Khóa / mở khóa tài khoản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleLock(int id, string returnUrl)
        {
            Account account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            if (account.AccountId == CurrentAccountId)
            {
                SetError("Không thể khóa tài khoản bạn đang đăng nhập.");
                return RedirectToLocal(returnUrl, "Index");
            }
            if (account.IsAdmin && !account.IsLocked)
            {
                SetError("Hãy bỏ quyền quản trị của \"" + account.Username + "\" trước khi khóa.");
                return RedirectToLocal(returnUrl, "Index");
            }

            account.IsLocked = !account.IsLocked;
            db.SaveChanges();
            SetSuccess((account.IsLocked ? "Đã khóa" : "Đã mở khóa") + " tài khoản \"" + account.Username + "\".");
            return RedirectToLocal(returnUrl, "Index");
        }

        // POST: /Admin/Account/ToggleAdmin/5 - Cấp / bỏ quyền quản trị
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleAdmin(int id, string returnUrl)
        {
            Account account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            if (account.AccountId == CurrentAccountId)
            {
                SetError("Không thể tự bỏ quyền quản trị của chính mình.");
                return RedirectToLocal(returnUrl, "Index");
            }
            if (account.IsLocked)
            {
                SetError("Tài khoản \"" + account.Username + "\" đang bị khóa, hãy mở khóa trước.");
                return RedirectToLocal(returnUrl, "Index");
            }

            account.IsAdmin = !account.IsAdmin;
            db.SaveChanges();
            SetSuccess(account.IsAdmin
                ? "Đã cấp quyền quản trị cho \"" + account.Username + "\" (có hiệu lực từ lần đăng nhập sau)."
                : "Đã bỏ quyền quản trị của \"" + account.Username + "\" (có hiệu lực từ lần đăng nhập sau).");
            return RedirectToLocal(returnUrl, "Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(int id, string returnUrl)
        {
            Account account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            if (account.AccountId == CurrentAccountId)
            {
                SetError("Hãy dùng trang Đổi mật khẩu để đổi mật khẩu của chính bạn.");
                return RedirectToLocal(returnUrl, "Index");
            }

            string temporary = PasswordHelper.CreateTemporaryPassword();
            account.Salt = PasswordHelper.CreateSalt();
            account.Password = PasswordHelper.Hash(temporary, account.Salt);
            db.SaveChanges();

            SetSuccess("Mật khẩu mới của \"" + account.Username + "\" là " + temporary
                + " – hãy báo cho người dùng và nhắc họ đổi lại sau khi đăng nhập.");
            return RedirectToLocal(returnUrl, "Index");
        }

        public ActionResult Delete(int id)
        {
            AccountRow row = db.Accounts
                .Where(a => a.AccountId == id)
                .Select(a => new AccountRow
                {
                    AccountId = a.AccountId,
                    Username = a.Username,
                    FullName = a.FullName,
                    Email = a.Email,
                    IsAdmin = a.IsAdmin,
                    IsLocked = a.IsLocked,
                    CreatedDate = a.CreatedDate,
                    CategoryCount = a.Categories.Count(),
                    TodoCount = a.Categories.SelectMany(c => c.TodoItems).Count(),
                    DoneCount = a.Categories.SelectMany(c => c.TodoItems).Count(t => t.Status == TodoStatus.Done)
                })
                .FirstOrDefault();
            if (row == null)
            {
                return HttpNotFound();
            }
            ViewBag.IsSelf = row.AccountId == CurrentAccountId;
            return View(row);
        }

        // POST: /Admin/Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Account account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }
            if (account.AccountId == CurrentAccountId)
            {
                SetError("Không thể xóa tài khoản bạn đang đăng nhập.");
                return RedirectToAction("Index");
            }
            if (account.IsAdmin)
            {
                SetError("Hãy bỏ quyền quản trị của \"" + account.Username + "\" trước khi xóa.");
                return RedirectToAction("Index");
            }

            string username = account.Username;
            // Các danh sách người khác chia sẻ cho tài khoản này không tự xóa theo, phải xóa trước
            db.CategoryShares.RemoveRange(db.CategoryShares.Where(s => s.AccountId == id));
            db.Accounts.Remove(account);
            db.SaveChanges();

            SetSuccess("Đã xóa tài khoản \"" + username + "\" và toàn bộ công việc của tài khoản này.");
            return RedirectToAction("Index");
        }
    }
}
