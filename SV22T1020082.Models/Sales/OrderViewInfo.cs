namespace SV22T1020082.Models.Sales
{
    /// <summary>
    /// Thông tin d?y d? c?a m?t don hàng (DTO)
    /// </summary>
    public class OrderViewInfo : Order
    {
        /// <summary>
        /// Tên nhân viên ph? trách don hàng
        /// </summary>
        public string EmployeeName { get; set; } = "";

        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = "";
        /// <summary>
        /// Tên giao d?ch c?a khách hàng
        /// </summary>
        public string CustomerContactName { get; set; } = "";
        /// <summary>
        /// Email c?a khách hàng
        /// </summary>
        public string CustomerEmail { get; set; } = "";
        /// <summary>
        /// Ði?n tho?i khách hàng
        /// </summary>
        public string CustomerPhone { get; set; } = "";
        /// <summary>
        /// Ð?a ch? c?a khách hàng
        /// </summary>
        public string CustomerAddress { get; set; } = "";

        /// <summary>
        /// Tên ngu?i giao hàng
        /// </summary>
        public string ShipperName { get; set; } = "";
        /// <summary>
        /// Ði?n tho?i ngu?i giao hàng
        /// </summary>
        public string ShipperPhone { get; set; } = "";
    }
}
