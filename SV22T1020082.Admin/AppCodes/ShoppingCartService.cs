using SV22T1020082.Models.Sales;

namespace SV22T1020082.Admin
{
    /// <summary>
    /// Cung c?p các ch?c nang x? lý trên gi? hàng.
    /// (gi? hàng luu trong session)
    /// </summary>
    public static class ShoppingCartService
    {
        /// <summary>
        /// Tên bi?n d? luu tr? gi? hàng trong session
        /// </summary>
        private const string CART = "ShoppingCart";

        /// <summary>
        /// L?y gi? hàng t? session
        /// /// <summary>
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }
        /// <summary>
        /// L?y thông tin 1 m?t hàng trong gi? hàng
        /// </summary>
        /// <param name="ProductID"></param>
        /// <returns></returns>
        public static OrderDetailViewInfo GetCartItem(int productID)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(m => m.ProductID == productID);
            return item;
        }

        /// <summary>
        /// Thêm m?t hàng vào gi? hàng
        /// </summary>
        /// <param name="item"></param>
        public static void AddItemToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(m => m.ProductID == item.ProductID);
            if (existItem == null)
            {
                cart.Add(item);
            }
            else
            {
                existItem.Quantity += item.Quantity;
                existItem.SalePrice = item.SalePrice;
            }
            ApplicationContext.SetSessionData(CART, cart);
        }

        /// <summary>
        /// C?p nh?t s? lu?ng và giá bán c?a m?t m?t hàng trong gi? hàng
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        public static void UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var existsItem = cart.Find(m => m.ProductID == productID);
            if (existsItem != null)
            {
                existsItem.Quantity = quantity;
                existsItem.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CART, cart);
            }
        }

        /// <summary>
        /// Xóa m?t m?t hàng kh?i gi? hàng
        /// </summary>
        /// <param name="productID"></param>
        public static void RemoveCartItem(int productID)
        {
            var cart = GetShoppingCart();
            int index = cart.FindIndex(m => m.ProductID == productID);
            if (index >= 0)
            {
                cart.RemoveAt(index);
                ApplicationContext.SetSessionData(CART, cart);
            }
        }

        /// <summary>
        /// Xoá toàn b? gi? hàng
        /// </summary>
        public static void ClearCart()
        {
            var cart = new List<OrderDetailViewInfo>();
            ApplicationContext.SetSessionData(CART, cart);
        }

    }
}