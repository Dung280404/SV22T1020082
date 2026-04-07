namespace SV22T1020082.Models.Security
{
    /// <summary>
    /// Thông tin tài kho?n ngu?i dùng
    /// </summary>
    public class UserAccount
    {
        /// <summary>
        /// Mã tài kho?n
        /// </summary>
        public string UserId { get; set; } = "";
        /// <summary>
        /// Tên dang nh?p
        /// </summary>
        public string UserName { get; set; } = "";
        /// <summary>
        /// Tên hi?n th? (thu?ng là h? tên c?a ngu?i dùng, ho?c có th? là tên dang nh?p n?u không có h? tên)
        /// </summary>
        public string DisplayName { get; set; } = "";
        /// <summary>
        /// Ð?a ch? email (n?u có)
        /// </summary>
        public string Email { get; set; } = "";
        /// <summary>
        /// Tên fie ?nh d?i di?n c?a ngu?i dùng (n?u có)
        /// </summary>
        public string Photo { get; set; } = "";
        /// <summary>
        /// Danh sách tên các vai trò/quy?n c?a ngu?i dùng, du?c phân cách b?i d?u ph?y (n?u có)
        /// </summary>
        public string RoleNames { get; set; } = "";
    }
}
