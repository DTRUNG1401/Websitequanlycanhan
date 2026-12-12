using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    // ===== Cửa hàng =====
    public class ProductTypeTab
    {
        public int ProductTypeId { get; set; }
        public string TypeName { get; set; }
        public int Count { get; set; }
    }

    public class ShopIndexViewModel
    {
        public int? TypeId { get; set; }
        public string Keyword { get; set; }
        public string Sort { get; set; }

        public List<ProductTypeTab> Types { get; set; }
        public int AllCount { get; set; }

        public PagedList<Product> Products { get; set; }

        public bool HasFilter
        {
            get { return !string.IsNullOrWhiteSpace(Keyword) || Sort != ShopSorts.Newest; }
        }

        public string CurrentTypeName
        {
            get
            {
                var tab = TypeId.HasValue ? Types.FirstOrDefault(t => t.ProductTypeId == TypeId.Value) : null;
                return tab != null ? tab.TypeName : null;
            }
        }
    }

    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }

        // Số lượng sản phẩm này đang có trong giỏ
        public int InCart { get; set; }

        // Số lượng còn có thể thêm vào giỏ
        public int CanAdd { get; set; }

        public List<Product> Related { get; set; }
    }

    // ===== Giỏ hàng =====
    public class CartLineViewModel
    {
        public CartItem Item { get; set; }

        // Số lượng tối đa được chọn (theo tồn kho)
        public int MaxQuantity { get; set; }
    }

    public class CartViewModel
    {
        public List<CartLineViewModel> Lines { get; set; }
        public List<string> Notices { get; set; }
        public int TotalQuantity { get; set; }

        // Tiền hàng trước khi giảm
        public decimal TotalAmount { get; set; }

        // Tài khoản Pro được giảm giá
        public bool IsPro { get; set; }
        public decimal Discount { get; set; }

        public decimal PayAmount
        {
            get { return TotalAmount - Discount; }
        }

        public bool IsEmpty
        {
            get { return Lines.Count == 0; }
        }
    }

    // ===== Đặt hàng =====
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
        [StringLength(100, ErrorMessage = "Tên người nhận tối đa 100 ký tự.")]
        [Display(Name = "Người nhận")]
        public string ReceiverName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại gồm 10 hoặc 11 chữ số, bắt đầu bằng số 0.")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        [StringLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự.")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
        [Display(Name = "Ghi chú cho người giao hàng")]
        public string Note { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn cách thanh toán.")]
        [Display(Name = "Cách thanh toán")]
        public string PaymentMethod { get; set; }

        // Phần tóm tắt giỏ hàng, chỉ để hiển thị
        public CartViewModel Cart { get; set; }
    }

    // ===== Đơn hàng của tôi =====
    public class MyOrderListViewModel
    {
        // null = tất cả trạng thái
        public string Status { get; set; }
        public Dictionary<string, int> Counts { get; set; }
        public PagedList<ShopOrder> Orders { get; set; }

        public int CountOf(string status)
        {
            int n;
            return Counts.TryGetValue(status ?? string.Empty, out n) ? n : 0;
        }
    }
}
