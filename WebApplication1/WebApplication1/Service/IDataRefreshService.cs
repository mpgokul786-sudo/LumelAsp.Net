namespace WebApplication1.Service
{
    public interface IDataRefreshService
    {
        Task<string> RefreshDataAsync(string csvFilePath);
    }
}
