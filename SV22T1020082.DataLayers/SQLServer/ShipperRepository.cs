using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.Common;
using SV22T1020082.Models.Partner;

namespace SV22T1020082.DataLayers.SQLServer
{
    /// <summary>
    /// Cài d?t các thao tác d? li?u cho Ngu?i giao hàng (Shipper) trên SQL Server
    /// </summary>
    public class ShipperRepository : IGenericRepository<Shipper>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Kh?i t?o v?i chu?i k?t n?i CSDL
        /// </summary>
        /// <param name="connectionString"></param>
        public ShipperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Truy v?n và tìm ki?m Shipper có phân trang
        /// </summary>
        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Shipper>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var parameters = new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    Offset = input.Offset,
                    PageSize = input.PageSize
                };

                // SQL l?y t?ng s? dòng và danh sách d? li?u theo trang
                string sql = @"
                    SELECT COUNT(*) FROM Shippers 
                    WHERE (ShipperName LIKE @SearchValue) OR (Phone LIKE @SearchValue);

                    SELECT * FROM Shippers 
                    WHERE (ShipperName LIKE @SearchValue) OR (Phone LIKE @SearchValue)
                    ORDER BY ShipperName
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

                // N?u PageSize = 0 thì l?y toàn b? (không phân trang)
                if (input.PageSize == 0)
                {
                    sql = @"
                        SELECT COUNT(*) FROM Shippers 
                        WHERE (ShipperName LIKE @SearchValue) OR (Phone LIKE @SearchValue);

                        SELECT * FROM Shippers 
                        WHERE (ShipperName LIKE @SearchValue) OR (Phone LIKE @SearchValue)
                        ORDER BY ShipperName;";
                }

                using (var multi = await connection.QueryMultipleAsync(sql, parameters))
                {
                    result.RowCount = await multi.ReadFirstAsync<int>();
                    result.DataItems = (await multi.ReadAsync<Shipper>()).ToList();
                }
            }

            return result;
        }

        /// <summary>
        /// L?y thông tin m?t Shipper theo mã ID
        /// </summary>
        public async Task<Shipper?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "SELECT * FROM Shippers WHERE ShipperID = @ShipperID";
                return await connection.QueryFirstOrDefaultAsync<Shipper>(sql, new { ShipperID = id });
            }
        }

        /// <summary>
        /// Thêm m?i m?t Shipper
        /// </summary>
        public async Task<int> AddAsync(Shipper data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"INSERT INTO Shippers(ShipperName, Phone)
                             VALUES(@ShipperName, @Phone);
                             SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        /// <summary>
        /// C?p nh?t thông tin Shipper
        /// </summary>
        public async Task<bool> UpdateAsync(Shipper data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Shippers 
                             SET ShipperName = @ShipperName, 
                                 Phone = @Phone
                             WHERE ShipperID = @ShipperID";

                int rowsAffected = await connection.ExecuteAsync(sql, data);
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Xóa Shipper theo ID
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "DELETE FROM Shippers WHERE ShipperID = @ShipperID";
                int rowsAffected = await connection.ExecuteAsync(sql, new { ShipperID = id });
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Ki?m tra Shipper có liên quan d?n các don hàng (Orders) hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Ki?m tra s? t?n t?i trong b?ng Orders (thu?ng là b?ng có FK d?n Shipper)
                string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Orders WHERE ShipperID = @ShipperID) THEN 1 ELSE 0 END";
                return await connection.ExecuteScalarAsync<bool>(sql, new { ShipperID = id });
            }
        }
    }
}