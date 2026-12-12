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
