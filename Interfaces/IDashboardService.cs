using OCMS2.ViewModels;

namespace OCMS2.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}