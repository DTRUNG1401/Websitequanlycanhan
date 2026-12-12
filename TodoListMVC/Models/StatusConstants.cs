using System;

namespace TodoListMVC.Models
{
    public static class TodoStatus
    {
        public const string NotStarted = "Chưa làm";
        public const string InProgress = "Đang làm";
        public const string Done = "Hoàn thành";

        public static readonly string[] All = { NotStarted, InProgress, Done };
    }

    public static class TodoPriority
    {
        public const string Low = "Thấp";
        public const string Medium = "Trung bình";
        public const string High = "Cao";

        // Thứ tự từ cao xuống thấp (dùng cho ô chọn)
        public static readonly string[] All = { High, Medium, Low };
    }

    public static class TodoRepeat
    {
        public const string Daily = "Hằng ngày";
        public const string Weekly = "Hằng tuần";
        public const string Monthly = "Hằng tháng";

        public static readonly string[] All = { Daily, Weekly, Monthly };

        // Hạn của lần kế tiếp: cộng thêm một chu kỳ cho tới khi nằm sau thời điểm hiện tại
        public static DateTime NextDue(DateTime due, string repeat, DateTime now)
        {
            DateTime next = Step(due, repeat);
            for (int i = 0; next <= now && i < 5000; i++)
            {
                next = Step(next, repeat);
            }
            return next;
        }

        private static DateTime Step(DateTime date, string repeat)
        {
            switch (repeat)
            {
                case Daily: return date.AddDays(1);
                case Weekly: return date.AddDays(7);
                default: return date.AddMonths(1);
            }
        }
    }

    public static class SubscriptionStatus
    {
        // Ba giá trị được lưu trong database
        public const string Pending = "Chờ xác nhận";
        public const string Confirmed = "Đã xác nhận";
        public const string Cancelled = "Đã hủy";

        // Ba tình trạng tính ra từ ngày bắt đầu / hết hạn của gói đã xác nhận
        public const string Queued = "Chờ đến lượt";
        public const string Active = "Đang dùng";
        public const string Expired = "Hết hạn";
    }

    public static class TicketStatus
    {
        public const string Waiting = "Chờ trả lời";
        public const string Answered = "Đã trả lời";
        public const string Closed = "Đã đóng";

        public static readonly string[] All = { Waiting, Answered, Closed };
    }

    // Tài khoản nhận tiền đăng ký gói Pro (thông tin mẫu dùng cho đồ án)
    public static class BankInfo
    {
        public const string BankName = "Ngân hàng TMCP Mẫu";
        public const string AccountNumber = "0123 4567 8999";
        public const string AccountName = "TODOLIST DEMO";
    }

    // Quyền lợi của tài khoản Pro
    public static class ProBenefits
    {
        public const int FreeCategoryLimit = 5;
        public const int FreeSubTaskLimit = 5;

        // Tài khoản mới được dùng thử Pro miễn phí trong 14 ngày kể từ lúc đăng ký
        public const int TrialDays = 14;
    }

    public static class CategoryColors
    {
        public static readonly string[][] All =
        {
            new[] { "#2563EB", "Xanh dương" },
            new[] { "#7C3AED", "Tím" },
            new[] { "#16A34A", "Xanh lá" },
            new[] { "#D97706", "Cam" },
            new[] { "#DB2777", "Hồng" },
            new[] { "#0891B2", "Xanh ngọc" },
            new[] { "#DC2626", "Đỏ" },
            new[] { "#475569", "Xám" }
        };

        public const string Default = "#2563EB";

        public static bool IsValid(string color)
        {
            foreach (var c in All)
            {
                if (c[0] == color)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
