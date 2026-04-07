using System.Security.Cryptography;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.Security;

namespace SV22T1020082.DataLayers.SQLServer
{
    public class EmployeeAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public EmployeeAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // Password hash is already done in Business/Controller layers
            string sql = @"SELECT CAST(EmployeeID AS nvarchar(50)) AS UserId,
                                  Email AS UserName,
                                  ISNULL(FullName, '') AS DisplayName,
                                  Email,
                                  ISNULL(Photo, '') AS Photo,
                                  ISNULL(RoleNames, N'') AS RoleNames
                           FROM Employees
                           WHERE Email = @Email AND Password = @Password AND IsWorking = 1";

            var parameters = new { Email = userName, Password = password };
            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, parameters);
        }

        public async Task<bool> ChangePassword(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // Password hash is already done in Business/Controller layers

            string sql = "UPDATE Employees SET Password = @Password WHERE Email = @Email";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Email = userName, Password = password });
            return rowsAffected > 0;
        }
    }
}