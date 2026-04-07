namespace SV22T1020082.Models.Partner
{
    /// <summary>
    /// Nhà cung c?p
    /// </summary>
    public class Supplier
    {
        /// <summary>
        /// Mã nhà cung c?p
        /// </summary>
        public int SupplierID { get; set; }
        /// <summary>
        /// Tên nhà cung c?p
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;
        /// <summary>
        /// Tên giao d?ch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;
        /// <summary>
        /// T?nh thành
        /// </summary>
        public string? Province { get; set; }
        /// <summary>
        /// Ð?a ch?
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Ði?n tho?i
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string? Email { get; set; }
    }
}
