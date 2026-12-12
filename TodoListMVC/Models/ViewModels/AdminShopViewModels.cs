using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    // ===== Quản lý sản phẩm =====
    public class ProductRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string TypeName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageFile { get; set; }
        public bool IsActive { get; set; }

        // Số lượng đã bán (không tính đơn đã hủy)
        public int Sold { get; set; }
    }

    public class AdminProductListViewModel
    {
        public PagedList<ProductRow> Products { get; set; }
        public List<ProductType> Types { get; set; }
        public string Keyword { get; set; }
        public int? TypeId { get; set; }

        // null = tất cả, "dang-ban", "het-hang", "ngung-ban"
        public string Filter { get; set; }

        public int TotalCount { get; set; }
        public int OnSaleCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int HiddenCount { get; set; }
    }

    public class ProductFormViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm.")]
        [Display(Name = "Loại sản phẩm")]
        public int? ProductTypeId { get; set; }

        [StringLength(4000, ErrorMessage = "Mô tả tối đa 4000 ký tự.")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
        [Range(0, 100000000, ErrorMessage = "Giá bán từ 0 đến 100.000.000 đồng.")]
        [Display(Name = "Giá bán (đồng)")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng tồn kho.")]
        [Range(0, 100000, ErrorMessage = "Số lượng tồn từ 0 đến 100.000.")]
        [Display(Name = "Số lượng tồn kho")]
        public int? Stock { get; set; }

        [Display(Name = "Đang bán (hiện trong cửa hàng)")]
        public bool IsActive { get; set; }

        // Ảnh hiện tại (khi sửa)
        public string ImageFile { get; set; }

        [Display(Name = "Xóa ảnh hiện tại")]
        public bool RemoveImage { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        public HttpPostedFileBase ImageUpload { get; set; }
    }

    // ===== Quản lý loại sản phẩm =====
    public class ProductTypeRow
    {
        public int ProductTypeId { get; set; }
        public string TypeName { get; set; }
        public int ProductCount { get; set; }
        public int OnSaleCount { get; set; }
    }

    public class ProductTypeFormViewModel
    {
        public int ProductTypeId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên loại.")]
        [StringLength(100, ErrorMessage = "Tên loại tối đa 100 ký tự.")]
        [Display(Name = "Tên loại")]
        public string TypeName { get; set; }
    }

    // ===== Quản lý đơn hàng =====
    public class AdminOrderRow
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Username { get; set; }
        public string ReceiverName { get; set; }
        public string Phone { get; set; }
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }

    public class AdminOrderListViewModel
    {
        public PagedList<AdminOrderRow> Orders { get; set; }
        public string Status { get; set; }
        public string Keyword { get; set; }
        public Dictionary<string, int> Counts { get; set; }

        public int CountOf(string status)
        {
            int n;
            return Counts.TryGetValue(status ?? string.Empty, out n) ? n : 0;
        }
    }
}
