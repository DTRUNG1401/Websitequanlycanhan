using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    // Cửa hàng dụng cụ lập kế hoạch: xem, tìm, lọc sản phẩm
    public class ShopController : AppController
    {
        private const int PageSize = 8;

        // GET: /Shop?type=1&keyword=so&sort=gia-tang&page=2
        public ActionResult Index(int? type, string keyword, string sort, int page = 1)
        {
            sort = ShopSorts.Normalize(sort);
            keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();

            IQueryable<Product> products = db.Products.Where(p => p.IsActive).ApplyKeyword(keyword);

            // Số sản phẩm của từng loại (theo từ khóa đang tìm)
            var counts = products.GroupBy(p => p.ProductTypeId)
                .Select(g => new { TypeId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.TypeId, x => x.Count);
            // Chỉ hiện tab của loại đang có sản phẩm bán, loại mới thêm chưa có sản phẩm thì ẩn
            var types = db.ProductTypes.Where(t => t.Products.Any(p => p.IsActive))
                .OrderBy(t => t.ProductTypeId).ToList()
                .Select(t => new ProductTypeTab
                {
                    ProductTypeId = t.ProductTypeId,
                    TypeName = t.TypeName,
                    Count = counts.ContainsKey(t.ProductTypeId) ? counts[t.ProductTypeId] : 0
                })
                .ToList();

            if (type.HasValue && types.Any(t => t.ProductTypeId == type.Value))
            {
                int typeId = type.Value;
                products = products.Where(p => p.ProductTypeId == typeId);
            }
            else
            {
                type = null;
            }

            var model = new ShopIndexViewModel
            {
                TypeId = type,
                Keyword = keyword,
                Sort = sort,
                Types = types,
                AllCount = counts.Values.Sum(),
                Products = new PagedList<Product>(products.ApplySort(sort), page, PageSize)
            };
            return View(model);
        }

        // GET: /Shop/Details/5
        public ActionResult Details(int id)
        {
            Product product = db.Products.Include(p => p.ProductType)
                .FirstOrDefault(p => p.ProductId == id && p.IsActive);
            if (product == null)
            {
                return HttpNotFound();
            }

            CartItem item = ShoppingCart.Get(Session).Find(id);
            int inCart = item != null ? item.Quantity : 0;
            int typeId = product.ProductTypeId;

            var model = new ProductDetailsViewModel
            {
                Product = product,
                InCart = inCart,
                CanAdd = System.Math.Max(0, System.Math.Min(product.Stock, ShoppingCart.MaxQuantity) - inCart),
                Related = db.Products
                    .Where(p => p.IsActive && p.ProductTypeId == typeId && p.ProductId != id)
                    .ApplySort(ShopSorts.Newest)
                    .Take(4)
                    .ToList()
            };
            return View(model);
        }
    }
}
