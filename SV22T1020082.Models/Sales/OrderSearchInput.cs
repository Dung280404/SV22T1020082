using SV22T1020082.Models.Common;

namespace SV22T1020082.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Từ ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateFrom { get; set; }
        /// <summary>
        /// Đến ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateTo { get; set; }
        public int CustomerID { get; set; }
        /// <summary>
        /// Khoảng ngày (định dạng "dd/MM/yyyy - dd/MM/yyyy")
        /// </summary>
        public string DateRange { get; set; } = string.Empty;
    }
}
