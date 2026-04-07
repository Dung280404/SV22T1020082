using SV22T1020082.Models.Security;

namespace SV22T1020082.DataLayers.Interfaces
{
    /// <summary>
    /// Ð?nh nghia các phép x? lý d? li?u liên quan d?n tài kho?n
    /// </summary>
    public interface IUserAccountRepository
    {
        /// <summary>
        /// Ki?m tra xem tên dang nh?p và m?t kh?u có h?p l? không
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Tr? v? thông tin c?a tài kho?n n?u thông tin dang nh?p h?p l?,
        /// ngu?c l?i tr? v? null
        /// </returns>
        Task<UserAccount?> AuthenticateAsync(string userName, string password);
        /// <summary>
        /// Ð?i m?t kh?u c?a tài kho?n
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> ChangePassword(string userName, string password);
    }
}
