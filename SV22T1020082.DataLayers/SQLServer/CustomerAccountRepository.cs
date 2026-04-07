using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.Security;

namespace SV22T1020082.DataLayers.SQLServer
{
    public class CustomerAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public CustomerAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Truy vấn từ bảng Customers
                string sql = @"SELECT CAST(CustomerID as nvarchar) AS UserId,
                                      Email AS UserName,
                                      CustomerName AS DisplayName,
                                      Email,
                                      N'' AS Photo,
                                      N'customer' AS RoleNames
                               FROM Customers
                               WHERE Email = @Email AND Password = @Password AND IsLocked = 0";

                var parameters = new { Email = userName, Password = password };
                return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, parameters);
            }
        }

        public async Task<bool> ChangePassword(string userName, string password)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sql = "UPDATE Customers SET Password = @Password WHERE Email = @Email";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Email = userName, Password = password });
                return rowsAffected > 0;
            }
        }
    }
}