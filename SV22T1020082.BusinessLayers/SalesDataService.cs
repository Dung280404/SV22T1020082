using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.DataLayers.SQLServer;
using SV22T1020082.Models.Common;
using SV22T1020082.Models.Sales;

namespace SV22T1020082.BusinessLayers
{
    /// <summary>
    /// X? lý d? li?u nghi?p v? bán hàng (Order)
    /// </summary>
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        public static Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
            => orderDB.ListAsync(input);

        public static Task<OrderViewInfo?> GetOrderAsync(int orderID)
            => orderDB.GetAsync(orderID);

        public static Task<int> AddOrderAsync(Order data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            data.DeliveryProvince = data.DeliveryProvince?.Trim() ?? string.Empty;
            data.DeliveryAddress = data.DeliveryAddress?.Trim() ?? string.Empty;

            if (data.CustomerID <= 0)
                throw new ArgumentException("Khách hàng không h?p l?.", nameof(data));
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                throw new ArgumentException("Ð?a ch? giao hàng không du?c d? tr?ng.", nameof(data));

            return orderDB.AddAsync(data);
        }

        public static Task<bool> UpdateOrderAsync(Order data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            data.DeliveryProvince = data.DeliveryProvince?.Trim() ?? string.Empty;
            data.DeliveryAddress = data.DeliveryAddress?.Trim() ?? string.Empty;

            if (data.CustomerID <= 0)
                throw new ArgumentException("Khách hàng không h?p l?.", nameof(data));
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                throw new ArgumentException("Ð?a ch? giao hàng không du?c d? tr?ng.", nameof(data));

            return orderDB.UpdateAsync(data);
        }

        public static Task<bool> DeleteOrderAsync(int orderID)
            => orderDB.DeleteAsync(orderID);

        #region Order Details

        public static Task<List<OrderDetailViewInfo>> ListOrderDetailsAsync(int orderID)
            => orderDB.ListDetailsAsync(orderID);

        public static Task<OrderDetailViewInfo?> GetOrderDetailAsync(int orderID, int productID)
            => orderDB.GetDetailAsync(orderID, productID);

        public static Task<bool> AddOrderDetailAsync(OrderDetail data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Quantity <= 0)
                throw new ArgumentException("S? lu?ng ph?i l?n hon 0.", nameof(data));
            if (data.SalePrice < 0)
                throw new ArgumentException("Giá bán không h?p l?.", nameof(data));

            return orderDB.AddDetailAsync(data);
        }

        public static Task<bool> UpdateOrderDetailAsync(OrderDetail data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Quantity <= 0)
                throw new ArgumentException("S? lu?ng ph?i l?n hon 0.", nameof(data));
            if (data.SalePrice < 0)
                throw new ArgumentException("Giá bán không h?p l?.", nameof(data));

            return orderDB.UpdateDetailAsync(data);
        }

        public static Task<bool> DeleteOrderDetailAsync(int orderID, int productID)
            => orderDB.DeleteDetailAsync(orderID, productID);

        public static Task<bool> DeleteOrderDetailsAsync(int orderID)
            => orderDB.DeleteDetailsAsync(orderID);

        #endregion
    }
}