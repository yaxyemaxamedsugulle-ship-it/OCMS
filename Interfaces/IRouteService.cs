using OCMS2.Models;
using Route = OCMS2.Models.Route;

namespace OCMS2.Interfaces
{
    public interface IRouteService
    {
        Task<List<OCMS2.Models.Route>> GetAllRoutesAsync();
        Task<OCMS2.Models.Route?> GetRouteByIdAsync(int id);
        Task<bool> CreateRouteAsync(OCMS2.Models.Route route);
        Task<bool> UpdateRouteAsync (OCMS2.Models.Route route);
        Task<bool> DeleteRouteAsync(int id);
    }
}