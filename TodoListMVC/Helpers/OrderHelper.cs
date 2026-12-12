using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    public static class OrderHelper
    {
        // Hủy đơn hàng và trả lại số lượng tồn kho cho từng sản phẩm
        public static void Cancel(ShopOrder order)
        {
            foreach (var detail in order.OrderDetails)
            {
                detail.Product.Stock += detail.Quantity;
            }
            order.Status = OrderStatus.Cancelled;
        }
    }
}
