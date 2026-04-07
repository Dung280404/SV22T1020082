using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.DataLayers.SQLServer;
using SV22T1020082.Models.Security;

namespace SV22T1020082.BusinessLayers
{
    /// <summary>
    /// Xử lý dữ liệu xác thực, tài khoản nhân viên và khách hàng
    /// </summary>
    public static class SecurityDataService
    {
        private static readonly IUserAccountRepository employeeAccountDB;
        private static readonly IUserAccountRepository customerAccountDB;

        static SecurityDataService()
        {
            employeeAccountDB = new EmployeeAccountRepository(Configuration.ConnectionString);
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Xác thực nhân viên đăng nhập Admin
        /// </summary>
        public static Task<UserAccount?> AuthorizeEmployeeAsync(string userName, string password)
            => employeeAccountDB.AuthenticateAsync(userName, password);

        /// <summary>
        /// Đổi mật khẩu nhân viên
        /// </summary>
        public static Task<bool> ChangeEmployeePasswordAsync(string userName, string password)
            => employeeAccountDB.ChangePassword(userName, password);

        /// <summary>
        /// Xác thực khách hàng đăng nhập Shop
        /// </summary>
        public static Task<UserAccount?> AuthorizeCustomerAsync(string userName, string password)
            => customerAccountDB.AuthenticateAsync(userName, password);

        /// <summary>
        /// Đổi mật khẩu khách hàng
        /// </summary>
        public static Task<bool> ChangeCustomerPasswordAsync(string userName, string password)
            => customerAccountDB.ChangePassword(userName, password);
    }
}
