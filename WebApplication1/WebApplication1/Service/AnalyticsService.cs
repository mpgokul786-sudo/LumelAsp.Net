using WebApplication1.Data;

namespace WebApplication1.Service
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly DatabaseHelper _db;

        public AnalyticsService(DatabaseHelper db) => _db = db;

        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            const string sql = "SELECT COALESCE(SUM((QuantitySold * UnitPrice) * (1 - Discount / 100) - ShippingCost), 0) FROM Orders WHERE DateOfSale >= @StartDate AND DateOfSale <= @EndDate";
            return await _db.SingleQueryAsync<decimal>(sql, new { StartDate = startDate.Date, EndDate = endDate.Date });
        }

        public async Task<int> GetCustomerCountAsync(DateTime startDate, DateTime endDate)
        {
            const string sql = "SELECT COUNT(DISTINCT CustomerID) FROM Orders WHERE DateOfSale >= @StartDate AND DateOfSale <= @EndDate";
            return await _db.SingleQueryAsync<int>(sql, new { StartDate = startDate.Date, EndDate = endDate.Date });
        }

        public async Task<int> GetOrderCountAsync(DateTime startDate, DateTime endDate)
        {
            const string sql = "SELECT COUNT(*) FROM Orders WHERE DateOfSale >= @StartDate AND DateOfSale <= @EndDate";
            return await _db.SingleQueryAsync<int>(sql, new { StartDate = startDate.Date, EndDate = endDate.Date });
        }

        public async Task<decimal> GetAverageOrderValueAsync(DateTime startDate, DateTime endDate)
        {
            const string sql = "SELECT COALESCE(AVG((QuantitySold * UnitPrice) * (1 - Discount / 100) - ShippingCost), 0) FROM Orders WHERE DateOfSale >= @StartDate AND DateOfSale <= @EndDate";
            return await _db.SingleQueryAsync<decimal>(sql, new { StartDate = startDate.Date, EndDate = endDate.Date });
        }
    }
}
