using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageFile { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal LineTotal
        {
            get { return Price * Quantity; }
        }
    }

    // Giỏ hàng lưu trong Session của từng người dùng
    [Serializable]
    public class ShoppingCart
    {
        public const int MaxQuantity = 99;

        private readonly List<CartItem> items = new List<CartItem>();

        public IList<CartItem> Items
        {
            get { return items; }
        }

        public bool IsEmpty
        {
            get { return items.Count == 0; }
        }

        public int TotalQuantity
        {
            get { return items.Sum(i => i.Quantity); }
        }

        public decimal TotalAmount
        {
            get { return items.Sum(i => i.LineTotal); }
        }

        public static ShoppingCart Get(HttpSessionStateBase session)
        {
            var cart = session[SessionKeys.Cart] as ShoppingCart;
            if (cart == null)
            {
                cart = new ShoppingCart();
                session[SessionKeys.Cart] = cart;
            }
            return cart;
        }

        public static int CountIn(HttpSessionStateBase session)
        {
            var cart = session == null ? null : session[SessionKeys.Cart] as ShoppingCart;
            return cart == null ? 0 : cart.TotalQuantity;
        }

        public CartItem Find(int productId)
        {
            return items.FirstOrDefault(i => i.ProductId == productId);
        }

        public void Add(Product product, int quantity)
        {
            CartItem item = Find(product.ProductId);
            if (item == null)
            {
                item = new CartItem { ProductId = product.ProductId };
                items.Add(item);
            }
            item.ProductName = product.ProductName;
            item.ImageFile = product.ImageFile;
            item.Price = product.Price;
            item.Quantity = Math.Min(item.Quantity + quantity, MaxQuantity);
        }

        public void SetQuantity(int productId, int quantity)
        {
            CartItem item = Find(productId);
            if (item == null)
            {
                return;
            }
            if (quantity <= 0)
            {
                items.Remove(item);
            }
            else
            {
                item.Quantity = Math.Min(quantity, MaxQuantity);
            }
        }

        public void Remove(int productId)
        {
            items.RemoveAll(i => i.ProductId == productId);
        }

        public void Clear()
        {
            items.Clear();
        }

        // Đối chiếu giỏ hàng với dữ liệu mới nhất trong database.
        // Bỏ sản phẩm ngừng bán hoặc hết hàng, giảm số lượng vượt tồn kho, cập nhật giá mới.
        public List<string> Refresh(IList<Product> products)
        {
            var notices = new List<string>();
            foreach (var item in items.ToList())
            {
                Product p = products.FirstOrDefault(x => x.ProductId == item.ProductId);
                if (p == null || !p.IsActive)
                {
                    items.Remove(item);
                    notices.Add("\"" + item.ProductName + "\" đã ngừng bán nên được bỏ khỏi giỏ hàng.");
                    continue;
                }
                if (p.Stock <= 0)
                {
                    items.Remove(item);
                    notices.Add("\"" + p.ProductName + "\" vừa hết hàng nên được bỏ khỏi giỏ hàng.");
                    continue;
                }
                if (item.Quantity > p.Stock)
                {
                    item.Quantity = p.Stock;
                    notices.Add("\"" + p.ProductName + "\" chỉ còn " + p.Stock + " sản phẩm, số lượng trong giỏ đã được giảm lại.");
                }
                if (item.Price != p.Price)
                {
                    notices.Add("Giá của \"" + p.ProductName + "\" đã đổi từ " + DisplayHelper.FormatMoney(item.Price) + " thành " + DisplayHelper.FormatMoney(p.Price) + ".");
                    item.Price = p.Price;
                }
                item.ProductName = p.ProductName;
                item.ImageFile = p.ImageFile;
            }
            return notices;
        }
    }
}
