using System;
using System.Globalization;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    public static class DisplayHelper
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] DayNames = { "Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7" };

        public static bool IsAllDay(DateTime date)
        {
            return date.Hour == 23 && date.Minute == 59;
        }

        public static string DayName(DateTime date)
        {
            return DayNames[(int)date.DayOfWeek];
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd/MM/yyyy", Inv);
        }

        public static string FormatDateTime(DateTime date)
        {
            return date.ToString("HH:mm - dd/MM/yyyy", Inv);
        }

        public static string FormatDue(DateTime? due)
        {
            if (!due.HasValue)
            {
                return "Không có hạn";
            }

            DateTime d = due.Value;
            int days = (d.Date - DateTime.Today).Days;
            string day;
            if (days == 0)
            {
                day = "Hôm nay";
            }
            else if (days == 1)
            {
                day = "Ngày mai";
            }
            else if (days == -1)
            {
                day = "Hôm qua";
            }
            else if (days > 1 && days < 7)
            {
                day = DayName(d);
            }
            else
            {
                day = d.ToString(d.Year == DateTime.Today.Year ? "dd/MM" : "dd/MM/yyyy", Inv);
            }
            return IsAllDay(d) ? day : day + " " + d.ToString("HH:mm", Inv);
        }

        public static string FormatDueLong(DateTime? due)
        {
            if (!due.HasValue)
            {
                return "Không có hạn";
            }
            DateTime d = due.Value;
            return (IsAllDay(d) ? "Cả ngày" : d.ToString("HH:mm", Inv)) + ", " + DayName(d) + " " + FormatDate(d);
        }

        public static string TimeAgo(DateTime date)
        {
            TimeSpan span = DateTime.Now - date;
            if (span.TotalMinutes < 1)
            {
                return "Vừa xong";
            }
            if (span.TotalHours < 1)
            {
                return (int)span.TotalMinutes + " phút trước";
            }
            if (span.TotalDays < 1)
            {
                return (int)span.TotalHours + " giờ trước";
            }
            if (span.TotalDays < 30)
            {
                return (int)span.TotalDays + " ngày trước";
            }
            return FormatDate(date);
        }

        public static string Greeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 11)
            {
                return "Chào buổi sáng";
            }
            if (hour < 13)
            {
                return "Chào buổi trưa";
            }
            if (hour < 18)
            {
                return "Chào buổi chiều";
            }
            return "Chào buổi tối";
        }

        public static int Percent(int part, int total)
        {
            return total <= 0 ? 0 : (int)Math.Round(part * 100.0 / total);
        }

        public static string PriorityCss(string priority)
        {
            switch (priority)
            {
                case TodoPriority.High:
                    return "prio-high";
                case TodoPriority.Medium:
                    return "prio-medium";
                default:
                    return "prio-low";
            }
        }

        private static readonly NumberFormatInfo Money = new NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalDigits = 0 };

        // 89000 -> "89.000 ₫"
        public static string FormatMoney(decimal amount)
        {
            return amount.ToString("N0", Money) + " ₫";
        }

        // 2 -> "DH00002"
        public static string OrderCode(int orderId)
        {
            return "DH" + orderId.ToString("D5", Inv);
        }

        // 2 -> "DK00002" (mã đăng ký gói, ghi vào nội dung chuyển khoản)
        public static string SubscriptionCode(int subscriptionId)
        {
            return "DK" + subscriptionId.ToString("D5", Inv);
        }

        // 3 -> "HT00003"
        public static string TicketCode(int ticketId)
        {
            return "HT" + ticketId.ToString("D5", Inv);
        }

        public static string SubscriptionStateCss(string state)
        {
            switch (state)
            {
                case SubscriptionStatus.Pending:
                    return "status-pending";
                case SubscriptionStatus.Active:
                    return "status-done";
                case SubscriptionStatus.Queued:
                    return "status-doing";
                default:
                    return "status-cancelled";
            }
        }

        public static string TicketStatusCss(string status)
        {
            switch (status)
            {
                case TicketStatus.Waiting:
                    return "status-pending";
                case TicketStatus.Answered:
                    return "status-done";
                default:
                    return "status-cancelled";
            }
        }

        public static string ProductImage(string imageFile)
        {
            return string.IsNullOrEmpty(imageFile) ? "~/Content/images/products/chua-co-anh.svg" : "~/Content/" + imageFile;
        }

        public static string OrderStatusCss(string status)
        {
            switch (status)
            {
                case OrderStatus.Pending:
                    return "status-pending";
                case OrderStatus.Shipping:
                    return "status-doing";
                case OrderStatus.Delivered:
                    return "status-done";
                default:
                    return "status-cancelled";
            }
        }

        public static string StatusCss(string status)
        {
            switch (status)
            {
                case TodoStatus.Done:
                    return "status-done";
                case TodoStatus.InProgress:
                    return "status-doing";
                default:
                    return "status-todo";
            }
        }
    }
}
