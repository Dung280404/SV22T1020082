using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.Models.DataDictionary;

namespace SV22T1020082.DataLayers.SQLServer
{
    /// <summary>
    /// Cài d?t truy v?n d? li?u T?nh thành t? SQL Server
    /// </summary>
    public class ProvinceRepository : IDataDictionaryRepository<Province>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public ProvinceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// L?y toàn b? danh sách t?nh thành
        /// </summary>
        /// <returns></returns>
        public async Task<List<Province>> ListAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Truy v?n l?y danh sách t?nh thành và s?p x?p theo tên
                string sql = "SELECT ProvinceName FROM Provinces ORDER BY ProvinceName";

                var list = await connection.QueryAsync<Province>(sql);
                return list.ToList();
            }
        }
    }
}