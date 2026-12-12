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

    public static class OrderStatus
    {
        public const string Pending = "Chờ xác nhận";
        public const string Shipping = "Đang giao";
        public const string Delivered = "Đã giao";
        public const string Cancelled = "Đã hủy";

        public static readonly string[] All = { Pending, Shipping, Delivered, Cancelled };

        // Trạng thái tiếp theo được phép chuyển tới (dùng cho trang quản trị)
        public static string[] NextOf(string status)
        {
            switch (status)
            {
                case Pending: return new[] { Shipping, Cancelled };
                case Shipping: return new[] { Delivered, Cancelled };
                default: return new string[0];
            }
        }
    }

    public static class PaymentMethods
    {
        public const string Cod = "Thanh toán khi nhận hàng";
        public const string BankTransfer = "Chuyển khoản ngân hàng";

        public static readonly string[] All = { Cod, BankTransfer };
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
        public const int ShopDiscountPercent = 10;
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
