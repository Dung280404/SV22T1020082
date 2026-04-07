using SV22T1020082.Models.Common;

namespace SV22T1020082.DataLayers.Interfaces
{
    /// <summary>
    /// Ð?nh nghia các phép x? lý d? li?u don gi?n trên m?t
    /// ki?u d? li?u T nào dó (T là m?t Entity/DomainModel nào dó)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Truy v?n, tìm ki?m d? li?u và tr? v? k?t qu? du?i d?ng du?c phân trang
        /// </summary>
        /// <param name="input">Ð?u vào tìm ki?m, phân trang</param>
        /// <returns></returns>
        Task<PagedResult<T>> ListAsync(PaginationSearchInput input);
        /// <summary>
        /// L?y d? li?u c?a m?t b?n ghi có mã là id (tr? v? null n?u không có d? li?u)
        /// </summary>
        /// <param name="id">Mã c?a d? li?u c?n l?y</param>
        /// <returns></returns>
        Task<T?> GetAsync(int id);
        /// <summary>
        /// B? sung m?t b?n ghi vào b?ng trong CSDL
        /// </summary>
        /// <param name="data">D? li?u c?n b? sung</param>
        /// <returns>Mã c?a dòng d? li?u du?c b? sung (thu?ng là IDENTITY)</returns>
        Task<int> AddAsync(T data);
        /// <summary>
        /// C?p nh?t m?t b?n ghi trong b?ng c?a CSDL
        /// </summary>
        /// <param name="data">D? li?u c?n c?p nh?t</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(T data);
        /// <summary>
        /// Xóa b?n ghi có mã là id
        /// </summary>
        /// <param name="id">Mã c?a b?n ghi c?n xóa</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        /// Ki?m tra xem m?t b?n ghi có mã là id có d? li?u liên quan hay không?
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> IsUsedAsync(int id);
    }
}
