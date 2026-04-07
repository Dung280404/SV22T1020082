using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.Catalog;
using SV22T1020082.Models.Common;

namespace SV22T1020082.DataLayers.SQLServer
{
    /// <summary>
    /// Cài d?t các thao tác d? li?u cho Lo?i hàng (Category) trên SQL Server
    /// </summary>
    public class CategoryRepository : IGenericRepository<Category>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm ki?m và l?y danh sách lo?i hàng có phân trang
        /// </summary>
        public async Task<PagedResult<Category>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Category>()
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

                // SQL l?y t?ng s? dòng và d? li?u phân trang
                // Tìm ki?m theo tên lo?i hàng ho?c mô t?
                string sql = @"
                    SELECT COUNT(*) FROM Categories 
                    WHERE (CategoryName LIKE @SearchValue) OR (Description LIKE @SearchValue);

                    SELECT * FROM Categories 
                    WHERE (CategoryName LIKE @SearchValue) OR (Description LIKE @SearchValue)
                    ORDER BY CategoryName
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

                if (input.PageSize == 0)
                {
                    sql = @"
                        SELECT COUNT(*) FROM Categories 
                        WHERE (CategoryName LIKE @SearchValue) OR (Description LIKE @SearchValue);

                        SELECT * FROM Categories 
                        WHERE (CategoryName LIKE @SearchValue) OR (Description LIKE @SearchValue)
                        ORDER BY CategoryName;";
                }

                using (var multi = await connection.QueryMultipleAsync(sql, parameters))
                {
                    result.RowCount = await multi.ReadFirstAsync<int>();
                    result.DataItems = (await multi.ReadAsync<Category>()).ToList();
                }
            }

            return result;
        }

        /// <summary>
        /// L?y thông tin m?t lo?i hàng theo ID
        /// </summary>
        public async Task<Category?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "SELECT * FROM Categories WHERE CategoryID = @CategoryID";
                return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { CategoryID = id });
            }
        }

        /// <summary>
        /// Thêm m?i m?t lo?i hàng
        /// </summary>
        public async Task<int> AddAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"INSERT INTO Categories(CategoryName, Description)
                             VALUES(@CategoryName, @Description);
                             SELECT CAST(SCOPE_IDENTITY() as int);";

                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        /// <summary>
        /// C?p nh?t thông tin lo?i hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Categories 
                             SET CategoryName = @CategoryName, 
                                 Description = @Description
                             WHERE CategoryID = @CategoryID";

                int rowsAffected = await connection.ExecuteAsync(sql, data);
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Xóa lo?i hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "DELETE FROM Categories WHERE CategoryID = @CategoryID";
                int rowsAffected = await connection.ExecuteAsync(sql, new { CategoryID = id });
                return rowsAffected > 0;
            }
        }

        /// <summary>
        /// Ki?m tra xem lo?i hàng có dang ch?a s?n ph?m nào hay không
        /// </summary>
        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Ki?m tra s? t?n t?i trong b?ng Products
                string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Products WHERE CategoryID = @CategoryID) THEN 1 ELSE 0 END";
                return await connection.ExecuteScalarAsync<bool>(sql, new { CategoryID = id });
            }
        }
    }
}