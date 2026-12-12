using System;
using System.Linq;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    // Các tab lọc đăng ký gói ở trang quản trị
    public static class SubscriptionFilters
    {
        public const string Pending = "cho-xac-nhan";
        public const string Active = "dang-dung";
        public const string Expired = "het-han";
        public const string Cancelled = "da-huy";

        public static readonly string[][] Tabs =
        {
            new[] { Pending, "Chờ xác nhận" },
            new[] { Active, "Đang dùng" },
            new[] { Expired, "Hết hạn" },
            new[] { Cancelled, "Đã hủy" }
        };

        public static bool IsValid(string filter)
        {
            return Tabs.Any(t => t[0] == filter);
        }
    }

    // Kiểm tra tài khoản Pro và tính quyền lợi đi kèm
    public static class ProHelper
    {
        // Lọc theo tab: "Đang dùng" gồm cả gói đã xác nhận nhưng chưa đến lượt
        public static IQueryable<Subscription> ApplyFilter(this IQueryable<Subscription> subscriptions, string filter, DateTime now)
        {
            switch (filter)
            {
                case SubscriptionFilters.Pending:
                    return subscriptions.Where(s => s.Status == SubscriptionStatus.Pending);
                case SubscriptionFilters.Active:
                    return subscriptions.Where(s => s.Status == SubscriptionStatus.Confirmed && s.EndDate > now);
                case SubscriptionFilters.Expired:
                    return subscriptions.Where(s => s.Status == SubscriptionStatus.Confirmed && s.EndDate <= now);
                case SubscriptionFilters.Cancelled:
                    return subscriptions.Where(s => s.Status == SubscriptionStatus.Cancelled);
                default:
                    return subscriptions;
            }
        }

        // Các gói đã được xác nhận và đang trong thời hạn
        public static IQueryable<Subscription> ActiveAt(this IQueryable<Subscription> subscriptions, DateTime now)
        {
            return subscriptions.Where(s => s.Status == SubscriptionStatus.Confirmed && s.StartDate <= now && s.EndDate > now);
        }

        // Tài khoản tạo sau mốc này vẫn đang trong 14 ngày dùng thử
        public static DateTime TrialCutoff(DateTime now)
        {
            return now.AddDays(-ProBenefits.TrialDays);
        }

        // Ngày hết dùng thử, null nếu đã qua 14 ngày dùng thử
        public static DateTime? TrialUntil(TodoListDBContext db, int accountId, DateTime now)
        {
            DateTime cutoff = TrialCutoff(now);
            DateTime? created = db.Accounts
                .Where(a => a.AccountId == accountId && a.CreatedDate > cutoff)
                .Select(a => (DateTime?)a.CreatedDate)
                .FirstOrDefault();
            return created.HasValue ? created.Value.AddDays(ProBenefits.TrialDays) : (DateTime?)null;
        }

        // Pro khi còn trong 14 ngày dùng thử hoặc có gói đã xác nhận đang trong thời hạn
        public static bool IsPro(TodoListDBContext db, int accountId)
        {
            DateTime now = DateTime.Now;
            DateTime cutoff = TrialCutoff(now);
            return db.Accounts.Any(a => a.AccountId == accountId
                && (a.CreatedDate > cutoff
                    || a.Subscriptions.Any(s => s.Status == SubscriptionStatus.Confirmed && s.StartDate <= now && s.EndDate > now)));
        }

        // Ngày hết hạn Pro (tính cả dùng thử và các gói gia hạn nối tiếp), null nếu đang là tài khoản miễn phí
        public static DateTime? ProUntil(TodoListDBContext db, int accountId)
        {
            if (!IsPro(db, accountId))
            {
                return null;
            }
            return NextStartDate(db, accountId, DateTime.Now);
        }

        // Ngày bắt đầu khi xác nhận gói mới: đang dùng Pro hoặc dùng thử thì nối tiếp sau ngày hết hạn, không bị mất ngày
        public static DateTime NextStartDate(TodoListDBContext db, int accountId, DateTime now)
        {
            DateTime? lastEnd = db.Subscriptions
                .Where(s => s.AccountId == accountId && s.Status == SubscriptionStatus.Confirmed && s.EndDate > now)
                .Max(s => s.EndDate);
            DateTime start = lastEnd.HasValue ? lastEnd.Value : now;

            DateTime? trialEnd = TrialUntil(db, accountId, now);
            if (trialEnd.HasValue && trialEnd.Value > start)
            {
                start = trialEnd.Value;
            }
            return start;
        }

        // Phần trăm tiết kiệm so với mua lẻ từng tháng theo giá gói ngắn nhất
        public static int SavingPercent(ServicePlan plan, ServicePlan basePlan)
        {
            if (basePlan == null || basePlan.Months <= 0 || plan.Months <= basePlan.Months)
            {
                return 0;
            }
            decimal full = basePlan.Price / basePlan.Months * plan.Months;
            if (full <= 0 || plan.Price >= full)
            {
                return 0;
            }
            return (int)Math.Round((full - plan.Price) * 100m / full, MidpointRounding.AwayFromZero);
        }
    }
}
