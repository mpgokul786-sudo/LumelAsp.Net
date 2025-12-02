namespace WebApplication1.Service
{
    public interface IAnalyticsService
    {
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
        Task<int> GetCustomerCountAsync(DateTime startDate, DateTime endDate);
        Task<int> GetOrderCountAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetAverageOrderValueAsync(DateTime startDate, DateTime endDate);
    }
}
