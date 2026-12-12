using System;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    public class AccountController : AppController
    {
        private const int MaxFailedLogins = 5;
        private static readonly TimeSpan LoginWindow = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan LoginLockDuration = TimeSpan.FromMinutes(5);

        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (CurrentAccountId > 0)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string username = model.Username.Trim();
            string limitKey = AttemptLimiter.KeyFor(Request, "login", username);
            TimeSpan retryAfter;
            if (AttemptLimiter.IsLocked(limitKey, out retryAfter))
            {
                ModelState.AddModelError(string.Empty, "Bạn đã nhập sai quá " + MaxFailedLogins
                    + " lần. Vui lòng thử lại sau " + AttemptLimiter.FormatWait(retryAfter) + ".");
                return View(model);
            }

            Account account = db.Accounts.FirstOrDefault(a => a.Username == username);
            if (account == null || !PasswordHelper.Verify(model.Password, account.Salt, account.Password))
            {
                bool locked = AttemptLimiter.Register(limitKey, MaxFailedLogins, LoginWindow, LoginLockDuration);
                ModelState.AddModelError(string.Empty, locked
                    ? "Bạn đã nhập sai " + MaxFailedLogins + " lần. Đăng nhập bị khóa " + AttemptLimiter.FormatWait(LoginLockDuration) + "."
                    : "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            if (account.IsLocked)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản này đã bị khóa. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }

            AttemptLimiter.Reset(limitKey);
            SignIn(account);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            if (CurrentAccountId > 0)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View(new RegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            string username = (model.Username ?? string.Empty).Trim();
            string email = (model.Email ?? string.Empty).Trim();
            if (username.Length > 0 && db.Accounts.Any(a => a.Username == username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã có người dùng.");
            }
            if (email.Length > 0 && db.Accounts.Any(a => a.Email == email))
            {
                ModelState.AddModelError("Email", "Email này đã được đăng ký.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string salt = PasswordHelper.CreateSalt();
            var account = new Account
            {
                Username = username,
                FullName = model.FullName.Trim(),
                Email = email,
                Salt = salt,
                Password = PasswordHelper.Hash(model.Password, salt),
                IsAdmin = false,
                IsLocked = false,
                CreatedDate = DateTime.Now
            };
            // Danh sách mặc định để người dùng thêm công việc được ngay
            account.Categories.Add(new Category { CategoryName = "Việc chung", Color = CategoryColors.Default, CreatedDate = DateTime.Now });

            db.Accounts.Add(account);
            db.SaveChanges();

            SignIn(account);
            SetSuccess("Chào mừng " + account.FullName + "! Tài khoản đã được tạo. Bạn được dùng thử đầy đủ tính năng Pro miễn phí "
                + ProBenefits.TrialDays + " ngày, đến hết ngày " + DisplayHelper.FormatDate(account.CreatedDate.AddDays(ProBenefits.TrialDays)) + ".");
            return RedirectToAction("Index", "Dashboard");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        [ActionName("Profile")]
        public ActionResult ShowProfile()
        {
            Account account = db.Accounts.Find(CurrentAccountId);
            if (account == null)
            {
                return HttpNotFound();
            }
            return View(BuildProfile(account, null));
        }

        // POST: /Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Profile")]
        public ActionResult UpdateProfile(ProfileViewModel model)
        {
            Account account = db.Accounts.Find(CurrentAccountId);
            if (account == null)
            {
                return HttpNotFound();
            }

            string email = (model.Email ?? string.Empty).Trim();
            int accountId = account.AccountId;
            if (email.Length > 0 && db.Accounts.Any(a => a.Email == email && a.AccountId != accountId))
            {
                ModelState.AddModelError("Email", "Email này đã được tài khoản khác sử dụng.");
            }

            if (!ModelState.IsValid)
            {
                return View(BuildProfile(account, model));
            }

            account.FullName = model.FullName.Trim();
            account.Email = email;
            db.SaveChanges();
            Session[SessionKeys.FullName] = account.FullName;

            SetSuccess("Đã cập nhật thông tin cá nhân.");
            return RedirectToAction("Profile");
        }

        // GET: /Account/ChangePassword
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        // POST: /Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Account account = db.Accounts.Find(CurrentAccountId);
            if (account == null)
            {
                Session.Clear();
                return RedirectToAction("Login");
            }

            if (!PasswordHelper.Verify(model.OldPassword, account.Salt, account.Password))
            {
                ModelState.AddModelError("OldPassword", "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            if (model.NewPassword == model.OldPassword)
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu mới phải khác mật khẩu hiện tại.");
                return View(model);
            }

            // Đổi mật khẩu thì tạo salt mới
            account.Salt = PasswordHelper.CreateSalt();
            account.Password = PasswordHelper.Hash(model.NewPassword, account.Salt);
            db.SaveChanges();

            SetSuccess("Đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.");
            return RedirectToAction("Profile");
        }

        private void SignIn(Account account)
        {
            // Tạo Session mới sau khi đăng nhập
            Session.Clear();
            Session[SessionKeys.AccountId] = account.AccountId;
            Session[SessionKeys.Username] = account.Username;
            Session[SessionKeys.FullName] = account.FullName;
            Session[SessionKeys.IsAdmin] = account.IsAdmin;
        }

        private ProfileViewModel BuildProfile(Account account, ProfileViewModel posted)
        {
            int accountId = account.AccountId;
            var model = posted ?? new ProfileViewModel { FullName = account.FullName, Email = account.Email };
            model.Username = account.Username;
            model.CreatedDate = account.CreatedDate;
            model.CategoryCount = db.Categories.Count(c => c.AccountId == accountId);
            model.TodoCount = db.TodoItems.Count(t => t.Category.AccountId == accountId);
            model.DoneCount = db.TodoItems.Count(t => t.Category.AccountId == accountId && t.Status == TodoStatus.Done);
            return model;
        }
    }
}
