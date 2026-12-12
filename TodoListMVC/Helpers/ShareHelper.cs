using System;
using System.Linq;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    // Chia sẻ danh sách (gói Pro).
    // Người được mời chỉ mở được danh sách khi chủ danh sách còn đang dùng Pro (kể cả đang dùng thử).
    public static class ShareHelper
    {
        // Mỗi danh sách chia sẻ cho tối đa 10 người
        public const int MaxMembers = 10;

        // Danh sách tài khoản này mở được: của mình, hoặc được chia sẻ và chủ còn dùng Pro
        public static IQueryable<Category> AccessibleBy(this IQueryable<Category> categories, int accountId, DateTime now)
        {
            DateTime trialCutoff = ProHelper.TrialCutoff(now);
            return categories.Where(c => c.AccountId == accountId
                || (c.Shares.Any(s => s.AccountId == accountId)
                    && (c.Account.CreatedDate > trialCutoff
                        || c.Account.Subscriptions.Any(p => p.Status == SubscriptionStatus.Confirmed && p.StartDate <= now && p.EndDate > now))));
        }

        // Chỉ các danh sách người khác chia sẻ cho tài khoản này
        public static IQueryable<Category> SharedWith(this IQueryable<Category> categories, int accountId, DateTime now)
        {
            DateTime trialCutoff = ProHelper.TrialCutoff(now);
            return categories.Where(c => c.AccountId != accountId
                && c.Shares.Any(s => s.AccountId == accountId)
                && (c.Account.CreatedDate > trialCutoff
                    || c.Account.Subscriptions.Any(p => p.Status == SubscriptionStatus.Confirmed && p.StartDate <= now && p.EndDate > now)));
        }

        // Công việc nằm trong các danh sách tài khoản này mở được
        public static IQueryable<TodoItem> AccessibleBy(this IQueryable<TodoItem> todos, int accountId, DateTime now)
        {
            DateTime trialCutoff = ProHelper.TrialCutoff(now);
            return todos.Where(t => t.Category.AccountId == accountId
                || (t.Category.Shares.Any(s => s.AccountId == accountId)
                    && (t.Category.Account.CreatedDate > trialCutoff
                        || t.Category.Account.Subscriptions.Any(p => p.Status == SubscriptionStatus.Confirmed && p.StartDate <= now && p.EndDate > now))));
        }
    }
}
