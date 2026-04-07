using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020082.Models.Dashboard;

namespace SV22T1020082.BusinessLayers
{
    public static class DashboardDataService
    {
        public static async Task<DashboardData> GetDashboardDataAsync()
        {
            var data = new DashboardData();
            using (var connection = new SqlConnection(Configuration.ConnectionString))
            {
                await connection.OpenAsync();
                
                string sql = @"
                    SELECT 
                        ISNULL((SELECT SUM(Quantity * SalePrice) FROM OrderDetails od JOIN Orders o ON od.OrderID = o.OrderID WHERE CAST(o.OrderTime AS DATE) = CAST(GETDATE() AS DATE) AND o.Status = 4), 0) as TodayRevenue,
                        (SELECT COUNT(*) FROM Orders) as TotalOrders,
                        (SELECT COUNT(*) FROM Customers) as TotalCustomers,
                        (SELECT COUNT(*) FROM Products) as TotalProducts
                ";

                data = await connection.QueryFirstOrDefaultAsync<DashboardData>(sql);
            }
            return data ?? new DashboardData();
        }
    }
}
