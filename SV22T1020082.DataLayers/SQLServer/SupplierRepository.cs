using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.Common;
using SV22T1020082.Models.Partner;

namespace SV22T1020082.DataLayers.SQLServer
{
    /// <summary>
    /// Cài d?t các thao tác d? li?u cho Nhà cung c?p trên SQL Server
    /// </summary>
    public class SupplierRepository : IGenericRepository<Supplier>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public SupplierRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm ki?m và l?y danh sách nhà cung c?p du?i d?ng phân trang
        /// </summary>
        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Supplier>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // T?o tham s? cho truy v?n
                var parameters = new
                {
                    SearchValue = $"%{input.SearchValue}%",
                    Offset = input.Offset,
                    PageSize = input.PageSize
                };

                // Câu l?nh SQL l?y d? li?u phân trang và d?m t?ng s? dòng
                string sql = @"
                    SELECT COUNT(*) FROM Suppliers 
                    WHERE (SupplierName LIKE @SearchValue) OR (ContactName LIKE @SearchValue);

                    SELECT * FROM Suppliers 
                    WHERE (SupplierName LIKE @SearchValue) OR (ContactName LIKE @SearchValue)
                    ORDER BY SupplierName
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

                if (input.PageSize == 0) // Tru?ng h?p không phân trang
                {
                    sql = @"
                        SELECT COUNT(*) FROM Suppliers 
                        WHERE (SupplierName LIKE @SearchValue) OR (ContactName LIKE @SearchValue);

                        SELECT * FROM Suppliers 
                        WHERE (SupplierName LIKE @SearchValue) OR (ContactName LIKE @SearchValue)
                        ORDER BY SupplierName;";
                }

                using (var multi = await connection.QueryMultipleAsync(sql, parameters))
                {
                    result.RowCount = await multi.ReadFirstAsync<int>();
                    result.DataItems = (await multi.ReadAsync<Supplier>()).ToList();
                }
            }

            return result;
        }

        /// <summary>
        /// L?y thông tin m?t nhà cung c?p theo ID
        /// </summary>
        public async Task<Supplier?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "SELECT * FROM Suppliers WHERE SupplierID = @SupplierID";
                return await connection.QueryFirstOrDefaultAsync<Supplier>(sql, new { SupplierID = id });
            }
        }

        /// <summary>
        /// Thêm m?i m?t nhà cung c?p
        /// </summary>
        public async Task<int> AddAsync(Supplier data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"INSERT INTO Suppliers(SupplierName, ContactName, Province, Address, Phone, Email)
                             VALUES(@SupplierName, @ContactName, @Province, @Address, @Phone, @Email);
                             SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        /// <summary>
        /// C?p nh?t thông tin nhà cung c?p
        /// </summary>
        public async Task<bool> UpdateAsync(Supplier data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Suppliers 
                             SET SupplierName = @SupplierName, 
                                 ContactName = @ContactName, 
                                 Province = @Province, 
                                 Address = @Address, 
                                 Phone = @Phone, 
                                 Email = @Email
                             WHERE SupplierID = @SupplierID";

                int rowsAffected = await connection.ExecuteAsync(sql, data);
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Xóa m?t nhà cung c?p
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "DELETE FROM Suppliers WHERE SupplierID = @SupplierID";
                int rowsAffected = await connection.ExecuteAsync(sql, new { SupplierID = id });
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Ki?m tra xem nhà cung c?p có dang du?c s? d?ng ? b?ng khác (vd: Products) hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Gi? s? có b?ng Products tham chi?u d?n SupplierID
                string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Products WHERE SupplierID = @SupplierID) THEN 1 ELSE 0 END";
                return await connection.ExecuteScalarAsync<bool>(sql, new { SupplierID = id });
            }
        }
    }
}