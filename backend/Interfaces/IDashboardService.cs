namespace backend.Interfaces;

public interface IDashboardService
{
    Task<DashboardData> GetDashboardDataAsync(string userId);
}
