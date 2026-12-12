using System.Linq;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    public static class ShopSorts
    {
        public const string Newest = "moi-nhat";
        public const string PriceAsc = "gia-tang";
        public const string PriceDesc = "gia-giam";
        public const string Name = "ten";

        public static readonly string[][] All =
        {
            new[] { Newest, "Mới nhất" },
            new[] { PriceAsc, "Giá thấp đến cao" },
            new[] { PriceDesc, "Giá cao đến thấp" },
            new[] { Name, "Tên A – Z" }
        };

        public static string Normalize(string sort)
        {
            return All.Any(s => s[0] == sort) ? sort : Newest;
        }
    }

    public static class ShopQuery
    {
        public static IQueryable<Product> ApplyKeyword(this IQueryable<Product> products, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return products;
            }
            string kw = keyword.Trim();
            return products.Where(p => p.ProductName.Contains(kw) || p.Description.Contains(kw));
        }

        // Sản phẩm còn hàng luôn đứng trước sản phẩm hết hàng
        public static IOrderedQueryable<Product> ApplySort(this IQueryable<Product> products, string sort)
        {
            var inStockFirst = products.OrderBy(p => p.Stock > 0 ? 0 : 1);
            switch (sort)
            {
                case ShopSorts.PriceAsc:
                    return inStockFirst.ThenBy(p => p.Price).ThenBy(p => p.ProductId);
                case ShopSorts.PriceDesc:
                    return inStockFirst.ThenByDescending(p => p.Price).ThenBy(p => p.ProductId);
                case ShopSorts.Name:
                    return inStockFirst.ThenBy(p => p.ProductName).ThenBy(p => p.ProductId);
                default:
                    return inStockFirst.ThenByDescending(p => p.CreatedDate).ThenByDescending(p => p.ProductId);
            }
        }
    }
}
