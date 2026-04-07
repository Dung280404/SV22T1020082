using SV22T1020082.Models.Common;
using SV22T1020082.Models.Sales;

namespace SV22T1020082.DataLayers.Interfaces
{
    /// <summary>
    /// Ð?nh nghia các ch?c nang x? lý d? li?u cho don hàng
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Tìm ki?m và l?y danh sách don hàng du?i d?ng phân trang
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input);
        /// <summary>
        /// L?y thông tin 1 don hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        Task<OrderViewInfo?> GetAsync(int orderID);
        /// <summary>
        /// B? sung don hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Mã don hàng du?c b? sung</returns>
        Task<int> AddAsync(Order data);
        /// <summary>
        /// C?p nh?t don hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(Order data);
        /// <summary>
        /// Xóa don hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int orderID);


        /// <summary>
        /// L?y danh sách m?t hàng trong don hàng
        /// </summary>
        /// <param name="orderID">Mã don hàng</param>
        /// <returns></returns>
        Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID);
        /// <summary>
        /// L?y thông tin chi ti?t c?a m?t m?t hàng trong m?t don hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID);
        /// <summary>
        /// B? sung m?t hàng vào don hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> AddDetailAsync(OrderDetail data);
        /// <summary>
        /// C?p nh?t s? lu?ng và giá bán c?a m?t m?t hàng trong don hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateDetailAsync(OrderDetail data);
        /// <summary>
        /// Xóa m?t m?t hàng kh?i don hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<bool> DeleteDetailAsync(int orderID, int productID);
        /// <summary>
        /// Xóa t?t c? m?t hàng c?a m?t don hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        Task<bool> DeleteDetailsAsync(int orderID);
    }
}
