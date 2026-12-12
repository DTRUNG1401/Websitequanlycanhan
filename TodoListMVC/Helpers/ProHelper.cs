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

        public static bool IsPro(TodoListDBContext db, int accountId)
        {
            DateTime now = DateTime.Now;
            return db.Subscriptions.Where(s => s.AccountId == accountId).ActiveAt(now).Any();
        }

        // Ngày hết hạn Pro (tính cả các gói gia hạn nối tiếp), null nếu đang là tài khoản miễn phí
        public static DateTime? ProUntil(TodoListDBContext db, int accountId)
        {
            if (!IsPro(db, accountId))
            {
                return null;
            }
            DateTime now = DateTime.Now;
            return db.Subscriptions
                .Where(s => s.AccountId == accountId && s.Status == SubscriptionStatus.Confirmed && s.EndDate > now)
                .Max(s => s.EndDate);
        }

        // Ngày bắt đầu khi xác nhận gói mới: nếu đang dùng Pro thì nối tiếp sau ngày hết hạn hiện tại
        public static DateTime NextStartDate(TodoListDBContext db, int accountId, DateTime now)
        {
            DateTime? lastEnd = db.Subscriptions
                .Where(s => s.AccountId == accountId && s.Status == SubscriptionStatus.Confirmed && s.EndDate > now)
                .Max(s => s.EndDate);
            return lastEnd.HasValue ? lastEnd.Value : now;
        }

        // Số tiền được giảm khi mua hàng, làm tròn xuống đến đồng
        public static decimal DiscountOf(decimal amount)
        {
            return decimal.Floor(amount * ProBenefits.ShopDiscountPercent / 100m);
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
